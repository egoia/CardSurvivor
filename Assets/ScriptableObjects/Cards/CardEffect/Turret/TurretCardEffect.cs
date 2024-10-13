using Unity.Mathematics;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObject/CardEffect/Turret")]
public class TurretCardEffect : CardEffect
{
    public GameObject turret;
    public float lifeTime;
    public override void onDrop(Vector3 dropLocation)
    {
        GameObject turretClone = Instantiate(turret, dropLocation, Quaternion.identity);
        Destroy(turretClone, lifeTime);
    }
}