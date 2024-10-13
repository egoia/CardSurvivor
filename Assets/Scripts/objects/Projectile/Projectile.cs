using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Projectile : MonoBehaviour
{
   
    public float speed;
    protected Vector3 direction;
    protected int damage;
    protected float knockBack;

    // Start is called before the first frame update
    void Start()
    {
        
        gameObject.GetComponent<Rigidbody2D>().velocity += (Vector2)direction*speed;
        transform.up=direction;
    }

    // Update is called once per frame
    void Update()
    {
        transform.up=direction;
        gameObject.GetComponent<Rigidbody2D>().velocity = (Vector2)direction*speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            hit(collision);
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

    public void setDirection(Vector3 direction){
        this.direction = direction;
    }
    
    public abstract void hit(Collider2D collision); 
}
