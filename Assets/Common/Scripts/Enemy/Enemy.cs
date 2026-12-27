using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(EnemyMovement))]
public class Enemy : MonoBehaviour, IEnemySub
{
    [SerializeField] private Slider bar;
    private EnemyHealthBar healthBar;
    private EnemyMovement enemyMovement;
    [SerializeField] private float health = 10;

    private AudioSource punchAudio;

    private float timer;
    [SerializeField, Min(0.01f)] private float endOfTime = 1f;
    [SerializeField, Min(0)] private float damage = 5f;

    public float Health
    {
        get => health;
        set
        {
            health = Mathf.Max(0f, value);
            healthBar?.UpdateHealthBar(health);
        }
    }
    public bool IsAlive { get { return health > 0; } }

    private void OnEnable()
    {
        timer = 0;
        EnemyController.SetActive(this, true);
    }

    private void OnDisable()
    {
        EnemyController.SetActive(this, false);
    }

    private void Awake()
    {
        punchAudio = GetComponent<AudioSource>();
        
        if (bar != null)
        {
            healthBar = new EnemyHealthBar(health, bar);

            healthBar.UpdateHealthBar(health);
        }
        enemyMovement = GetComponent<EnemyMovement>();
    }

    public void OnTriggered()
    {
        if (enemyMovement.IsPlayerInAttackRange())
        {
            timer += Time.deltaTime;
            if (timer >= endOfTime)
            {
                timer = 0;
                if (punchAudio != null)
                    punchAudio.Play();
                enemyMovement.Target.TakeDamage(damage);
            }
        }
        else
        {
            timer = 0;
        }
    }

    public bool TryDeactivate()
    {
        if (IsAlive)
            return false;

        Die();
        return true;
    }

    public void Die()
    {
        Debug.Log("Enemy died");
        Destroy(gameObject);
    }
}