using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyGroupScriptableObject", menuName = "ScriptableObject/EnemyScriptableObject")]
public class EnemyGroupScriptableObject : ScriptableObject
{
    public int bonusHealthPoint;
    public int maxSpawnedEnemies;
    [SerializeField] private int currentSpawnedEnemies;
    public int spawningEnemyNumber;
    public GameObject preFab;

    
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


}
