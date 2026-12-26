using UnityEngine;

public class Sword : MonoBehaviour, IWeapon
{
    private const float BaseDamage = 10f;
    private const float MinHitInterval = 0.2f;
    private const float ComboWindow = 1.25f;

    private Enemy lastTarget;
    private float lastHitTime;
    private bool comboReady;

    private void OnCollisionEnter(Collision collision)
    {
        Damage(collision.collider.GetComponentInParent<Enemy>());
    }

    private void OnTriggerEnter(Collider other)
    {
        Damage(other.GetComponentInParent<Enemy>());
    }

    private void OnDisable()
    {
        lastTarget = null;
        comboReady = false;
    }

    public void Damage(Enemy enemy)
    {
        if (enemy == null || !enemy.IsAlive)
            return;

        float now = Time.time;
        bool sameTarget = enemy == lastTarget;
        if (sameTarget && now < lastHitTime + MinHitInterval)
            return;

        bool doubleHit = sameTarget && comboReady && now <= lastHitTime + ComboWindow;
        enemy.Health -= doubleHit ? BaseDamage * 2f : BaseDamage;

        lastTarget = enemy;
        lastHitTime = now;
        comboReady = !doubleHit;
    }
}
