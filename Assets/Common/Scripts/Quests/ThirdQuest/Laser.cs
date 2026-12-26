using UnityEngine;

public class Laser : MonoBehaviour
{
    [Header("Laser Settings")]
    public GameObject laserBeam;
    public Transform laserSpawnPoint;
    public float laserLength = 10f;
    public LayerMask hitLayerMask;

    private GameObject activeLaser;
    private Transform hitTarget;
    private int sampledFrame = -1;

    private void OnDisable()
    {
        sampledFrame = -1;
        hitTarget = null;
        if (activeLaser != null)
            activeLaser.SetActive(false);
    }

    private void Update() => SampleBeam();

    private void SampleBeam()
    {
        if (sampledFrame == Time.frameCount)
            return;

        sampledFrame = Time.frameCount;
        hitTarget = null;
        if (laserSpawnPoint == null)
            return;

        float length = Mathf.Max(0f, laserLength);
        if (Physics.Raycast(laserSpawnPoint.position, laserSpawnPoint.forward, out RaycastHit hit, length, hitLayerMask))
        {
            hitTarget = hit.collider.transform;
            length = hit.distance;
        }

        if (activeLaser == null && laserBeam != null)
            activeLaser = Instantiate(laserBeam, laserSpawnPoint, false);
        if (activeLaser == null)
            return;

        if (!activeLaser.activeSelf)
            activeLaser.SetActive(true);
        Transform beam = activeLaser.transform;
        beam.localRotation = Quaternion.identity;
        float scale = Mathf.Abs(laserSpawnPoint.lossyScale.z);
        float localLength = scale > Mathf.Epsilon ? length / scale : 0f;
        beam.localScale = new Vector3(0.1f, 0.1f, localLength);
        beam.localPosition = Vector3.forward * (localLength * 0.5f);
    }

    public bool IsLaserHittingTarget(Transform targetPoint)
    {
        if (!isActiveAndEnabled || targetPoint == null)
            return false;

        SampleBeam();
        return hitTarget == targetPoint;
    }
}