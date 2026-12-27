using UnityEngine;

public class Potion : MonoBehaviour
{
    private const float HealthPoints = 25f;
    private bool consumed;

    private void OnCollisionEnter(Collision collision)
    {
        if (consumed)
            return;

        Player player = collision.collider.GetComponentInParent<Player>();
        if (player == null)
            return;

        consumed = true;
        player.Heal(HealthPoints);
        Destroy(gameObject);
    }
}