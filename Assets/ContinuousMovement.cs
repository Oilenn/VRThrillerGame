using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit;
using Unity.XR.CoreUtils;

[RequireComponent(typeof(CharacterController), typeof(XROrigin))]
public class ContinuousMovement : MonoBehaviour
{
    public XRNode inputSource;
    public InputHelpers.Button couchActivationButton;
    public LayerMask groundLayer;
    public XRController leftController;
    private Vector2 inputAxis;
    private CharacterController character;
    private XROrigin rig;
    public float gravity = -9.81f;
    private readonly float heightOffset = 0.2f;
    private float fallingSpeed;
    public float activationThreshold = 0.0000000001f;

    [SerializeField]
    private float speed = 1f;

    public bool enableCrouch { get; set; } = true;

    // Start is called before the first frame update
    private InputDevice device;

    private void Awake()
    {
        character = GetComponent<CharacterController>();
        rig = GetComponent<XROrigin>();
    }

    private void FixedUpdate()
    {
        if (rig.Camera == null)
            return;

        CapsuleFollowHeadset();
        Quaternion headYaw = Quaternion.Euler(0, rig.Camera.transform.eulerAngles.y, 0);
        Vector3 direction = headYaw * new Vector3(inputAxis.x, 0, inputAxis.y);
        fallingSpeed = CheckIfGrounded() ? 0f : fallingSpeed + gravity * Time.fixedDeltaTime;
        character.Move((direction * speed + Vector3.up * fallingSpeed) * Time.fixedDeltaTime);
    }

    private void Update()
    {
        if (!device.isValid)
            device = InputDevices.GetDeviceAtXRNode(inputSource);
        if (!device.TryGetFeatureValue(CommonUsages.primary2DAxis, out inputAxis))
            inputAxis = Vector2.zero;
    }

    private bool CheckIfGrounded()
    {
        Vector3 rayStart = transform.TransformPoint(character.center);
        float rayLength = character.center.y + 0.01f;
        bool hasHit = Physics.SphereCast(rayStart, character.radius, Vector3.down, out RaycastHit hitInfo, rayLength, groundLayer);
        return hasHit;
    }

    private void CapsuleFollowHeadset()
    {
        // Physical crouching follows the headset without moving the camera.
        character.height = Mathf.Max(2f * character.radius, rig.CameraInOriginSpaceHeight + heightOffset);
        Vector3 capsuleCenter = transform.InverseTransformPoint(rig.Camera.transform.position);
        character.center = new Vector3(capsuleCenter.x, character.height / 2 + character.skinWidth, capsuleCenter.z);
    }
}