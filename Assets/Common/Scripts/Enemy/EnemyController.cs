using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private Transform levelGeometry;
    private readonly List<IEnemySub> enemies = new List<IEnemySub>();
    private readonly List<EnemyMovement> fighters = new List<EnemyMovement>();
    private SkeletonRoutes routes;

    private static event System.Action<IEnemySub, bool> ActivityChanged;

    internal static void SetActive(IEnemySub enemy, bool active) =>
        ActivityChanged?.Invoke(enemy, active);

    private void OnActivityChanged(IEnemySub enemy, bool active)
    {
        if (active)
            Register(enemy);
        else
            Unregister(enemy);
    }

    private void OnEnable()
    {
        ActivityChanged += OnActivityChanged;
        if (levelGeometry != null)
        {
            MeshCollider[] panels = levelGeometry.GetComponentsInChildren<MeshCollider>();
            if (panels.Length > 0)
                routes = new SkeletonRoutes(panels);
        }

        foreach (Enemy enemy in FindObjectsByType<Enemy>(FindObjectsSortMode.None))
            if (enemy.isActiveAndEnabled)
                Register(enemy);
        foreach (Spider spider in FindObjectsByType<Spider>(FindObjectsSortMode.None))
            if (spider.isActiveAndEnabled)
                Register(spider);
    }

    private void OnDisable()
    {
        ActivityChanged -= OnActivityChanged;
        foreach (EnemyMovement fighter in fighters)
        {
            if (fighter == null)
                continue;
            fighter.Formation = null;
            fighter.Routes = null;
        }
        fighters.Clear();
        enemies.Clear();
        routes = null;
    }

    private void Register(IEnemySub enemy)
    {
        if (((MonoBehaviour)enemy).gameObject.scene != gameObject.scene || enemies.Contains(enemy))
            return;

        enemies.Add(enemy);
        if (enemy is Enemy skeleton && skeleton.TryGetComponent(out EnemyMovement fighter))
        {
            fighters.Add(fighter);
            fighter.Formation = new SkeletonFormation(fighter, fighters);
            fighter.Routes = routes;
        }
    }

    private void Unregister(IEnemySub enemy)
    {
        if (!enemies.Remove(enemy))
            return;

        if (enemy is Enemy skeleton && skeleton.TryGetComponent(out EnemyMovement fighter))
        {
            fighters.Remove(fighter);
            fighter.Formation = null;
            fighter.Routes = null;
        }
    }

    private void Update()
    {
        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            IEnemySub enemy = enemies[i];
            if (!enemy.TryDeactivate())
                enemy.OnTriggered();
        }
    }
}