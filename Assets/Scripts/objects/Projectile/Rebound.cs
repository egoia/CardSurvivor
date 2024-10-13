using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rebound : Projectile
{
    public int nb_rebound;
    public float rayonDetection;
    public float disableDuration;
    public float timeBetweenHits;
    public override void hit(Collider2D collision)
    {
        StartCoroutine(DisableCollisionCoroutine(disableDuration));
        collision.gameObject.GetComponent<EnemyStatus>().takeDamage(this.damage);
        collision.gameObject.GetComponent<EnemyMovement>().knockback(direction*knockBack);
   
        if(nb_rebound>0){
            Collider2D[] Targets = Physics2D.OverlapCircleAll(transform.position, rayonDetection, LayerMask.GetMask("Enemy"), 0);
            for (int i = 0; i < Targets.Length; i++)
            {
                if(Targets[i]!=collision){
                    //on veut que plus la distance est grande plus il met de temps et moins elle est grande moins elle met de temps
                    //la valeur de distance nécessaire pour avoir besoin de la totalité du temsp
                    float distMax = 30;
                    float realTime = Vector2.Distance(Targets[i].transform.position,gameObject.transform.position)/distMax*timeBetweenHits;
                    realTime = realTime > timeBetweenHits ? timeBetweenHits : realTime;
                    //On calcule la vitesse que le projectile doit avoir pour atteindre la cible dans TimeBetweenHits unité de temps
                    Vector2 newSpeed = (Vector2)(Targets[i].transform.position - gameObject.transform.position)/realTime
                                        + Targets[i].GetComponent<Rigidbody2D>().velocity;
                    this.direction = newSpeed.normalized;
                    this.speed = newSpeed.magnitude;
                    break;
                }
            }
        }
        else{
            Destroy(gameObject); 
        }
        nb_rebound--;
    }
    private IEnumerator DisableCollisionCoroutine(float disableDuration)
    {
        Collider2D collider2D = gameObject.GetComponent<Collider2D>();
        // Désactiver le collider
        collider2D.enabled = false;

        // Attendre pendant la durée spécifiée
        yield return new WaitForSeconds(disableDuration);

        // Réactiver le collider
        collider2D.enabled = true;
    }

}
