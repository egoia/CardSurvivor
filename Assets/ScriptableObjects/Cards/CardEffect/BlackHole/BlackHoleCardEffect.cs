using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObject/CardEffect/BlackHole")]
public class BlackHoleCardEffect : CardEffect
{
    public GameObject blackHole;
    public float lifeTime;
    public override void onDrop(Vector3 dropLocation)
    {
        GameObject blackHoleClone = Instantiate(blackHole, dropLocation, Quaternion.identity);
        Destroy(blackHoleClone, lifeTime);

    }
}
