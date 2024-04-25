using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using Unity.VisualScripting;
using UnityEngine;

public class NormalCanon : Canon
{
    public int degats;
    public float knockback;
    public NormalCanon(Transform canonEnd, int degats, float knockback) : base(null, canonEnd)
    {
        this.bulletPrefab = Resources.Load<GameObject>("GameObjectsPreFab/bullet");
        this.knockback = knockback;
        this.degats = degats;
    }

    override public void shoot()
    {
        GameObject.Find("Canon").GetComponent<Animator>().Play("normalCanonShoot");
        GameObject bullet = GameObject.Instantiate(bulletPrefab, canonEnd.position, Quaternion.identity);
        bullet.GetComponent<Bullet>().setDamage(degats);
        bullet.GetComponent<Bullet>().setKnockBack(knockback);
        GameObject.Destroy(bullet, 5f);
    }
}
