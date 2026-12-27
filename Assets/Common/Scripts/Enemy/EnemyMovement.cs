using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
public class EnemyMovement : MonoBehaviour
{
    private const float SearchRadius = 12f;
    private const float PursuitRadius = 18f;
    private const float StrikeHalfWidth = 0.05f;
    private const float StopTolerance = 0.001f;

    [SerializeField] private Transform player;
    [SerializeField] private Enemy enemy;
    [SerializeField] private float followSpeed = 0.1f;
    [SerializeField] private float distanceThreshold = 1.4f;

    private readonly Collider[] obstacles = new Collider[16];
    private Rigidbody body;
    private BoxCollider hitbox;
    private float bodyRadius;
    private CharacterController playerController;
    private Transform playerRoot;
    private bool pursuing;

    internal SkeletonFormation Formation { get; set; }
    internal Vector3 Center => hitbox.bounds.center;
    internal float Radius => bodyRadius;
    internal bool IsLiving => isActiveAndEnabled && enemy != null && enemy.isActiveAndEnabled && enemy.IsAlive;
    internal SkeletonRoutes Routes { get; set; }
    public Player Target { get; private set; }

    private float nextTargetSearch;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        hitbox = GetComponent<BoxCollider>();
        enemy = GetComponent<Enemy>();

        // The turning box must clear corners even when its long side faces the wall.
        Vector3 size = Vector3.Scale(hitbox.size, transform.lossyScale);
        size.y = 0;
        bodyRadius = size.magnitude * 0.5f;
    }

    private void ResolveTarget()
    {
        nextTargetSearch = Time.time + 0.5f;
        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject == null)
                return;

            player = playerObject.transform;
        }

        Target = player.GetComponentInParent<Player>();
        if (Target == null)
        {
            player = null;
            return;
        }
        playerController = player.GetComponentInParent<CharacterController>();
        playerRoot = playerController != null ? playerController.transform : player;
    }

    private void OnDisable()
    {
        Formation?.Release();
    }

    private void FixedUpdate()
    {
        if (!TryGetPlayerDirection(out Vector3 direction))
        {
            Formation?.Release();
            pursuing = false;
            return;
        }

        Vector3 start = Center;
        bool direct = TryDirectTravel(start, direction, out Vector3 travel);
        if (!direct)
        {
            Formation?.Release();
            if (Routes == null || !Routes.TryGetTurn(start, start + direction, out Vector3 turn))
                return;

            travel = turn - start;
            if (!CanTravel(start, travel))
                return;
        }
        else if (Formation != null && Formation.TryFlank(start, direction, distanceThreshold, out Vector3 flank))
        {
            travel = flank;
        }

        pursuing = true;
        Vector3 step = Vector3.ClampMagnitude(travel, followSpeed * Time.fixedDeltaTime);
        if (Formation != null && step.sqrMagnitude > StopTolerance * StopTolerance)
            step = Formation.ReserveStep(step, direction);

        if (step.sqrMagnitude > StopTolerance * StopTolerance)
            body.MovePosition(body.position + step);

        Vector3 look = direct ? direction : step;
        if (look.sqrMagnitude > StopTolerance * StopTolerance)
            body.MoveRotation(Quaternion.Slerp(body.rotation, Quaternion.LookRotation(look), followSpeed * Time.fixedDeltaTime));
    }

    private bool TryDirectTravel(Vector3 start, Vector3 direction, out Vector3 travel)
    {
        float remaining = direction.magnitude - distanceThreshold;
        travel = Vector3.zero;
        if (remaining > StopTolerance)
        {
            travel = direction.normalized * remaining;
            if (!CanTravel(start, travel))
                return false;
        }

        return CanStrike(start + travel, direction - travel);
    }

    internal bool CanStandAt(Vector3 target, Vector3 offset)
    {
        Vector3 position = target + offset;
        return (Routes == null || Routes.HasFloor(position, Vector3.zero)) &&
               IsClear(position, Vector3.zero, Quaternion.identity, bodyRadius, bodyRadius) &&
               CanStrike(position, -offset);
    }

    internal bool CanSidestep(Vector3 step)
    {
        // Leave enough room to turn after stepping sideways in a doorway.
        float margin = bodyRadius * Mathf.Sqrt(2f);
        return CanTravel(Center, step) && IsClear(Center + step, Vector3.zero, Quaternion.identity, margin, margin);
    }

    internal bool CanReachSlot(Vector3 start, Vector3 travel)
    {
        return travel.sqrMagnitude <= StopTolerance * StopTolerance || CanTravel(start, travel);
    }

    private bool CanTravel(Vector3 start, Vector3 travel)
    {
        return travel.sqrMagnitude > StopTolerance * StopTolerance &&
               (Routes == null || Routes.HasFloor(start, travel)) &&
               IsClear(start, travel, Quaternion.LookRotation(travel), bodyRadius, 0f) &&
               IsClear(start + travel, Vector3.zero, Quaternion.identity, bodyRadius, bodyRadius);
    }

    private bool CanStrike(Vector3 start, Vector3 direction)
    {
        Quaternion facing = direction.sqrMagnitude > StopTolerance * StopTolerance
            ? Quaternion.LookRotation(direction)
            : Quaternion.identity;
        return IsClear(start, direction, facing, StrikeHalfWidth, 0f);
    }

    public bool IsPlayerInAttackRange()
    {
        return TryGetPlayerDirection(out Vector3 direction) &&
               direction.magnitude <= distanceThreshold + StopTolerance &&
               CanStrike(Center, direction) &&
               (Formation == null || !Formation.BlocksStrike(direction));
    }

    private bool TryGetPlayerDirection(out Vector3 direction)
    {
        direction = Vector3.zero;
        if (!IsLiving)
            return false;

        if ((Target == null || player == null) && Time.time >= nextTargetSearch)
            ResolveTarget();
        if (player == null || Target == null || !Target.isActiveAndEnabled)
            return false;

        Vector3 target = playerController != null ? playerController.bounds.center : player.position;
        Bounds bounds = hitbox.bounds;
        direction = target - bounds.center;

        // A detour can initially take a skeleton farther away from its target.
        float radius = pursuing ? PursuitRadius : SearchRadius;
        if (direction.sqrMagnitude >= radius * radius || Mathf.Abs(direction.y) > bounds.extents.y)
            return false;

        direction.y = 0;
        return true;
    }

    private bool IsClear(Vector3 start, Vector3 offset, Quaternion facing, float halfWidth, float padding)
    {
        Vector3 center = start + offset * 0.5f;

        // Test the torso up to the head, leaving clearance for uneven floor tiles.
        float halfHeight = hitbox.bounds.extents.y;
        center.y += halfHeight * 0.25f;
        float halfLength = Mathf.Max(offset.magnitude * 0.5f + padding, StopTolerance);
        Vector3 halfExtents = new Vector3(halfWidth, halfHeight * 0.75f, halfLength);
        int count = Physics.OverlapBoxNonAlloc(center, halfExtents, obstacles, facing,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

        if (count == obstacles.Length)
            return false;

        for (int i = 0; i < count; i++)
        {
            Collider obstacle = obstacles[i];
            if (obstacle.transform.IsChildOf(playerRoot))
                continue;

            Rigidbody other = obstacle.attachedRigidbody;
            if (other != null && other.GetComponent<Sword>() != null)
                continue;

            return false;
        }

        return true;
    }
}