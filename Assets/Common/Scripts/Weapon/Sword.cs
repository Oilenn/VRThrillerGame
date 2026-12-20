using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//Класс для меча
public class Sword : MonoBehaviour, IWeapon
{
    //дамаг от конкретного оружия, в этом случае от меча
    private float damageHp = 10;

    private void OnCollisionEnter(Collision collision)
    {
        Damage(collision.collider.GetComponentInParent<Enemy>());
    }

    private void OnTriggerEnter(Collider other)
    {
        Damage(other.GetComponentInParent<Enemy>());
    }

    public void Damage(Enemy enemy)
    {
        if (enemy != null && enemy.IsAlive)
        {
            enemy.Health -= damageHp;
        }
    }
}
