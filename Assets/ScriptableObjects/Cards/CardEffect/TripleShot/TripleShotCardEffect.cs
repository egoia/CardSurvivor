using UnityEngine;
using System.Collections;

[CreateAssetMenu(menuName = "ScriptableObject/CardEffect/TripleShot")]

public class TripleShotCardEffect : CardEffect
{
    public float effectTime;
    public int nb_projectile;
    public float cadence;

    public override void onDrop(Vector3 dropLocation)
    {
        GameObject.Find("Player").GetComponent<PlayerStatus>().StartCoroutine(TripleShotCoroutine());
    }

    private IEnumerator TripleShotCoroutine(){
        PlayerStatus player = GameObject.Find("Player").GetComponent<PlayerStatus>();
        float playerCadence = player.cadence;
        int playerProjectile = player.nb_projectile;
        player.cadence = cadence;
        player.nb_projectile = nb_projectile;
        yield return new WaitForSeconds(effectTime);
        player.cadence = playerCadence;
        player.nb_projectile = playerProjectile;
    }
}