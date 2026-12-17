using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    private List<IEnemySub> enemies;

    private void Awake()
    {
        //Ищем все объекты врагов на сцене
        enemies = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None).OfType<IEnemySub>().ToList();
    }

    //Вызываем всех подписчиков врагов в одном месте
    private void Update()
    {
        for (int index = 0; index < enemies.Count;)
        {
            IEnemySub enemy = enemies[index];
            if ((MonoBehaviour)enemy == null || enemy.TryDeactivate())
            {
                enemies.RemoveAt(index);
                continue;
            }

            enemy.OnTriggered();
            index++;
        }
    }
}
