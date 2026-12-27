using UnityEngine;

public class InteractionButton : MonoBehaviour
{
    public bool IsPressed { get; private set; }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Hand") || collision.collider.CompareTag("Hand"))
            IsPressed = true;
    }
}