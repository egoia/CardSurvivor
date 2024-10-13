
using System.Collections;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObject/CardEffect/Ricochet")]

public class RicochetCardEffect : CardEffect
{
    public GameObject projectile;
    public float knockback;
    public int degats;

    public override void onDrop(Vector3 dropLocation)
    {
        Transform canonEnd = GameObject.Find("bulletSpawner").transform;
        GameObject.Find("Canon").GetComponent<CanonAim>().StartCoroutine(RicochetCoroutine(dropLocation-canonEnd.position, canonEnd, dropLocation));
        
    }

    public IEnumerator RicochetCoroutine(Vector3 cible, Transform canonEnd, Vector3 dropLocation){
        CanonAim canonAim= GameObject.Find("Canon").GetComponent<CanonAim>();
        canonAim.canFire = false;

        Animator animator = canonAim.GetComponent<Animator>();
        animator.Play("HeavyShot");

        // Attendre que l'animation commence
        yield return new WaitForEndOfFrame();

        // Obtenir des informations sur l'état de l'animation
        AnimatorStateInfo animationState = animator.GetCurrentAnimatorStateInfo(0);

        // Attendre que l'animation soit terminée
        while (animationState.IsName("HeavyShot") && animationState.normalizedTime < 1.0f)
        {
            yield return null;
            animationState = animator.GetCurrentAnimatorStateInfo(0);
        }
        //canonAim.transform.up = (dropLocation-canonAim.transform.position).normalized;

        GameObject fire = GameObject.Instantiate(projectile, canonEnd.position, Quaternion.identity);
        //fire.GetComponent<Rebound>().setDirection((dropLocation-canonAim.transform.position).normalized);
        fire.GetComponent<Rebound>().setDamage(degats);
        fire.GetComponent<Rebound>().setKnockBack(knockback);
        fire.GetComponent<Rebound>().setDirection(GameObject.Find("Canon").transform.up);

        yield return new WaitForSeconds(0.2f);
        // L'animation est terminée, continuer le reste de la coroutine
        canonAim.canFire = true;

        
    }

    
}

