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
            group.getDrop().spawn(transform.position);
            Destroy(gameObject);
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


    private void OnDestroy()
    {
        this.group.substractEnemy(gameObject);
        EnemySpawn.enemies.Remove(gameObject);
        
    }
}
