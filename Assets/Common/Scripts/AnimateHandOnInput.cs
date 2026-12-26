using UnityEngine;
using UnityEngine.InputSystem;

public class AnimateHandOnInput : MonoBehaviour
{
    public InputActionProperty pinchAnimationAction;
    public InputActionProperty gripAnimationAction;
    public Animator handAnimator;

    private void Update()
    {
        if (handAnimator == null)
            return;

        handAnimator.SetFloat("Trigger", pinchAnimationAction.action?.ReadValue<float>() ?? 0f);
        handAnimator.SetFloat("Grip", gripAnimationAction.action?.ReadValue<float>() ?? 0f);
    }
}