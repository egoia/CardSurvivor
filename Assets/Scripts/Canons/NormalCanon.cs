using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class NormalCanon : Canon
{
    public NormalCanon(Transform canonEnd) : base(null,canonEnd)
    {
        this.bulletPrefab = Resources.Load<GameObject>("GameObjectsPreFab/bullet");
    }

    override public void shoot()
    {
        GameObject bullet = GameObject.Instantiate(bulletPrefab, canonEnd.position, Quaternion.identity);
        GameObject.Destroy(bullet, 5f);
    }
}
