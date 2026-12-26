using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(Rigidbody), typeof(XRGrabInteractable))]
public class Lever : MonoBehaviour
{
    private Rigidbody rb;
    private XRGrabInteractable grabInteractable;
    private Transform hand;
    public bool IsGrabbed => hand != null;

    [Header("Movement Limits")]
    public Vector2 xRotationLimits = new Vector2(-30f, 30f);
    public Vector2 yRotationLimits = new Vector2(-30f, 30f);

    private Vector3 initialInteractorPosition;
    private Quaternion initialRotation;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        grabInteractable = GetComponent<XRGrabInteractable>();
        rb.constraints |= RigidbodyConstraints.FreezePosition;
    }

    private void OnEnable()
    {
        grabInteractable.selectEntered.AddListener(OnGrab);
        grabInteractable.selectExited.AddListener(OnRelease);
    }

    private void OnDisable()
    {
        grabInteractable.selectEntered.RemoveListener(OnGrab);
        grabInteractable.selectExited.RemoveListener(OnRelease);
        hand = null;
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        hand = args.interactorObject.transform;
        initialInteractorPosition = hand.position;
        initialRotation = rb.rotation;
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        if (args.interactorObject.transform == hand)
            hand = null;
    }

    private void FixedUpdate()
    {
        if (!IsGrabbed)
            return;

        Vector3 delta = hand.position - initialInteractorPosition;
        float x = Mathf.Clamp(delta.z * 100f, xRotationLimits.x, xRotationLimits.y);
        float y = Mathf.Clamp(-delta.x * 100f, yRotationLimits.x, yRotationLimits.y);
        rb.MoveRotation(initialRotation * Quaternion.Euler(x, y, 0));
    }
}