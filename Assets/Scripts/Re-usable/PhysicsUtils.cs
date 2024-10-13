using UnityEngine;

public class PhysicsUtils 
{
    public static void applyPullForce(Transform target, Transform pulled, Rigidbody2D rb2d, float pullArea, float maxSpeedForce, float pullForce, float leftForce){
        Vector2 dirVec = target.transform.position - pulled.position;
        float distance = dirVec.magnitude;
        //si la force de base est infèrieur à 0.5 on la met à 0
        float forceBaseValue = (pullArea/distance) >= 0.5 ? (pullArea/distance):0;
        if(forceBaseValue>0){
            //restreindre la force de base entre 0 et maxSpeedForce
            forceBaseValue=Mathf.Clamp(forceBaseValue, 0, maxSpeedForce);
            //find the left direction
            Vector2 left = new Vector2(-dirVec.normalized.y, dirVec.normalized.x);
            //calcul et application de la force
            Vector2 force = forceBaseValue*(dirVec.normalized*pullForce+left*leftForce);
            applyForceToSpeed(force.magnitude, force.normalized, rb2d, 1); 
            rb2d.velocity = force;
        }
        
    }

    public static void applyForceToSpeed(float maxSpeed, Vector2 target, Rigidbody2D rb2d, float accelerationRate){
        Vector2 speedDiff = new Vector2(maxSpeed*target.x,maxSpeed*target.y)-rb2d.velocity;
        rb2d.AddForce(speedDiff * accelerationRate,ForceMode2D.Force);
    }
}