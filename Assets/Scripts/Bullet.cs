using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float bulletSpeed;
    private Vector3 bulletDir;

    private int damage;
    private float knockBack;

    // Start is called before the first frame update
    void Start()
    {
        bulletDir = GameObject.Find("Canon").transform.up*-1;
        gameObject.GetComponent<Rigidbody2D>().velocity += (Vector2)bulletDir*bulletSpeed;
        transform.up=bulletDir;

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            collision.gameObject.GetComponent<EnemyStatus>().takeDamage(this.damage);
            collision.gameObject.GetComponent<EnemyMovement>().knockback(bulletDir*knockBack);
            Destroy(gameObject);
        }
    }

    public void setDamage(int damage)
    {
        this.damage = damage;
    }

    public void setKnockBack(float kockBack)
    {
        this.knockBack = kockBack;
    }
}

