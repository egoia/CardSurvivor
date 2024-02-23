using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyStatus : MonoBehaviour
{
    public int healthPoint;
    [SerializeField] private EnemyGroupScriptableObject group;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (healthPoint <= 0)
        {
            destroy();
        }
    }

    public void takeDamage(int dmg)
    {
        this.healthPoint -= dmg;
    }

    public void setGroupParent(EnemyGroupScriptableObject group)
    {
        this.group = group; 
        healthPoint += group.bonusHealthPoint;
    }

    public void destroy()
    {
        //despawn
        this.group.substractEnemy(gameObject);
        EnemySpawn.enemies.Remove(gameObject);
        Destroy(gameObject);
    }
}
