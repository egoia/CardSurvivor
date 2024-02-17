using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Canon 
{
    public GameObject bulletPrefab;
    public Transform canonEnd;

    public Canon(GameObject bullet, Transform canonEnd) 
    {
        this.canonEnd= canonEnd;
        this.bulletPrefab = bullet;
    }

    public abstract void shoot();
}
