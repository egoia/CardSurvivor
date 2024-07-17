using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[CreateAssetMenu(fileName = "EnemyGroupScriptableObject", menuName = "ScriptableObject/EnemyScriptableObject")]
public class EnemyGroupScriptableObject : ScriptableObject
{
    public int bonusHealthPoint;
    public int maxSpawnedEnemies;
    [SerializeField] private int currentSpawnedEnemies;
    public int spawningEnemyNumber;
    public GameObject preFab;
    public List<ConsumableScriptableObject> drop;
    public List<int> dropRate;
    
    public void addEnemy(GameObject newEnemy)
    {
        currentSpawnedEnemies++;
    }

    public void substractEnemy(GameObject deadEnemy)
    {
        currentSpawnedEnemies--;
    }

    public int getCurrentSpawnedEnemies()
    {
        return currentSpawnedEnemies;
    }

    private void OnEnable()
    {
        currentSpawnedEnemies=0;
    }

    public ConsumableScriptableObject getDrop(){
        if(drop.Count==1)return drop[0];
        else if(drop.Count<1)throw new Exception("drop objects list is empty");
        else{
            System.Random random = new System.Random();
            int n = random.Next(1,101);
            for (int i = 0;i<dropRate.Count;++i){
                if((n-=dropRate[i])<=0)return drop[i];
            }
            throw new Exception("got nothing");
        }
    }

}
