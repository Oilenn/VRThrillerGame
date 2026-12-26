using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    private const float MaxHealth = 100f;

    [SerializeField] private Slider healthBar;
    [SerializeField] private float health = MaxHealth;

    private AudioSource playerPain;

    public float Health => health;

    private void Awake()
    {
        playerPain = GetComponent<AudioSource>();
        if (healthBar != null)
            healthBar.maxValue = MaxHealth;

        SetHealth(health);
    }

    public void Heal(float amount)
    {
        if (amount > 0 && health > 0 && health < MaxHealth)
            SetHealth(health + amount);
    }

    public void TakeDamage(float amount)
    {
        if (health <= 0 || amount <= 0)
            return;

        if (playerPain != null)
            playerPain.Play();

        SetHealth(health - amount);
    }

    private void SetHealth(float value)
    {
        health = value < 1f ? 0f : Mathf.Clamp(value, 0f, MaxHealth);
        if (healthBar != null)
            healthBar.value = health;

        if (health == 0)
            SceneManager.LoadScene(GameScenes.MainMenu);
    }
}
