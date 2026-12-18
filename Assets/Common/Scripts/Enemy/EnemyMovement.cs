using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovement : MonoBehaviour, IEnemySub
{
    private const float SearchRadius = 12f;

    [SerializeField] private Transform player;
    [SerializeField] private Enemy enemy;
    [SerializeField] private float followSpeed = 0.1f; // Скорость следования
    [SerializeField] private float distanceThreshold = 1.4f; // Минимальное расстояние до игрока

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        enemy = gameObject.GetComponent<Enemy>();   
    }

    public void OnTriggered()
    {
        if (!TryGetPlayerDirection(out Vector3 direction) || direction.magnitude <= distanceThreshold)
            return;

        direction.Normalize();
        transform.position += direction * followSpeed * Time.deltaTime;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, followSpeed * Time.deltaTime);
    }

    public bool IsPlayerInAttackRange()
    {
        return TryGetPlayerDirection(out Vector3 direction) && direction.magnitude <= distanceThreshold;
    }

    private bool TryGetPlayerDirection(out Vector3 direction)
    {
        direction = Vector3.zero;
        if (player == null)
            return false;

        direction = player.position - transform.position;
        if (direction.magnitude >= SearchRadius)
            return false;

        direction.y = 0;
        return true;
    }

    public bool TryDeactivate()
    {
        return enemy == null || !enemy.IsAlive;
    }
}
