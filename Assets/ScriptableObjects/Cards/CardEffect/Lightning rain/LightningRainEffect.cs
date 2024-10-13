using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObject/CardEffect/LightningRain")]
public class LightningRainEffect : CardEffect
{
    public int degats;
    public int nb_strike;
    public GameObject cloud;

    public override void onDrop(Vector3 dropLocation)
    {
        Collider2D[] targets = Physics2D.OverlapCircleAll(GameObject.Find("Player").transform.position,32, LayerMask.GetMask("Enemy"));
        for (int i = 0;i<nb_strike && i<targets.Length; i++){
            GameObject.Find("Player").GetComponent<PlayerStatus>().StartCoroutine(LightningCoroutine(targets[i]));
            
            
        }
    }

    public IEnumerator LightningCoroutine(Collider2D target){
        GameObject cloudInstance = Instantiate(cloud, target.transform);
        cloudInstance.transform.up = Vector2.up;
        Animator animator = cloudInstance.GetComponent<Animator>();
        animator.Play("FoudreAnim");

        // Attendre que l'animation commence
        yield return new WaitForEndOfFrame();

        // Obtenir des informations sur l'état de l'animation
        AnimatorStateInfo animationState = animator.GetCurrentAnimatorStateInfo(0);

        // Attendre que l'animation soit terminée
        while (animationState.IsName("FoudreAnim") && animationState.normalizedTime < 1.0f)
        {
            
            yield return null;
            if(cloudInstance==null) yield break;
            animationState = animator.GetCurrentAnimatorStateInfo(0);
        }

        //animation terminée
        target.gameObject.GetComponent<EnemyStatus>().takeDamage(degats);
        Destroy(cloudInstance);

    }

}
