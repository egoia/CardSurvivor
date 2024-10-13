using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : Projectile

{
    public override void hit(Collider2D collision)
    {
        collision.gameObject.GetComponent<EnemyStatus>().takeDamage(this.damage);
        collision.gameObject.GetComponent<EnemyMovement>().knockback(direction*knockBack);
        Destroy(gameObject);
    }
}

