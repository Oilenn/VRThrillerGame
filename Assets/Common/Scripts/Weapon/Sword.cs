using System.Collections.Generic;
using UnityEngine;

public class Sword : MonoBehaviour, IWeapon
{
    private const float BaseDamage = 10f;
    private const float MinHitInterval = 0.2f;
    private const float ComboWindow = 1.25f;

    private readonly List<(Enemy Target, float Time)> recentHits = new List<(Enemy, float)>();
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
        recentHits.Clear();
        lastTarget = null;
        comboReady = false;
    }

    public void Damage(Enemy enemy)
    {
        if (enemy == null || !enemy.IsAlive)
            return;

        float now = Time.time;
        for (int i = recentHits.Count - 1; i >= 0; i--)
        {
            var hit = recentHits[i];
            if (hit.Target == null || now >= hit.Time + MinHitInterval)
                recentHits.RemoveAt(i);
            else if (hit.Target == enemy)
                return;
        }

        bool doubleHit = enemy == lastTarget && comboReady && now <= lastHitTime + ComboWindow;
        enemy.Health -= doubleHit ? BaseDamage * 2f : BaseDamage;
        recentHits.Add((enemy, now));

        lastTarget = enemy;
        lastHitTime = now;
        comboReady = !doubleHit;
    }
}
