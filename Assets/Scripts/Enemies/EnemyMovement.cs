using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    GameObject player;
    public float maxSpeed;
    private Vector3 target;
    private Rigidbody2D rb2d;
    public float accelerationRate;

    public float knockBackResistance;
    public float knockBackTime;
    private bool isKnockBack;
    private float knockBackTimer;

    // Start is called before the first frame update
    void Start()
    {
        //isKnockBack = false;
        player = GameObject.FindGameObjectWithTag("Player");
        rb2d= GetComponent<Rigidbody2D>(); 
    }

    // Update is called once per frame
    void Update()
    {
        //get the direction
        target = new Vector2(player.transform.position.x - this.transform.position.x,player.transform.position.y - this.transform.position.y);
        target.Normalize();

    }

    private void FixedUpdate()
    {
        if (isKnockBack)
        {
            knockBackTimer += Time.deltaTime;
            if (knockBackTimer >= knockBackTime)
            {
                isKnockBack= false;
                knockBackTimer = 0;
            } 
        }
        else
        {
            Vector2 speedDiff = new Vector2(maxSpeed*target.x,maxSpeed*target.y)-rb2d.velocity;
            rb2d.AddForce(speedDiff * accelerationRate,ForceMode2D.Force);
            //this.transform.position = Vector2.MoveTowards(this.transform.position, player.transform.position, speed*Time.deltaTime);

        }

        this.transform.up = target;
    }


    public void knockback(Vector2 knockbackPush)
    {
        if (!isKnockBack) {
            isKnockBack = true;
            if (knockBackResistance > knockbackPush.magnitude) // si la resistance est plus grande que la force il n'y a pas de knockback
            {
                isKnockBack = false;
                return;
            }
            //on normalize car vecteur pas toujours normalisé
            Vector2 knockbackForce = knockbackPush-(Vector2)target.normalized*(knockBackResistance*-1);
            rb2d.AddForce(knockbackForce, ForceMode2D.Impulse); 
        }
       
    }
}
