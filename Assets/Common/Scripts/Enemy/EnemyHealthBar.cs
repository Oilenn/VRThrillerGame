using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar
{
    private readonly Slider healthBar;
    private readonly float maxHealth;

    public EnemyHealthBar(float maxHealth, Slider healthBar)
    {
        this.maxHealth = maxHealth;
        this.healthBar = healthBar;
    }

    public void UpdateHealthBar(float currentHealth)
    {
        if (healthBar != null)
            healthBar.normalizedValue = maxHealth > 0f ? Mathf.Clamp01(currentHealth / maxHealth) : 0f;
    }
}