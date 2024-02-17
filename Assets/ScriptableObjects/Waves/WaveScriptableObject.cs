using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static EnemySpawn;

[CreateAssetMenu(fileName = "WaveScriptableObject", menuName = "ScriptableObject/WaveScriptableObject")]
public class WaveScriptableObject : ScriptableObject
{
    public List<EnemyGroupScriptableObject> enemyGroups;
    public float spawnInterval;
    [HideInInspector] public int totalEnemyNumber;

    public void calculateTotalEnemyNumber()
    {
        foreach(var group in enemyGroups)
        {
            totalEnemyNumber += group.maxSpawnedEnemies;
        }
    }
    public float calculateCurrentEnemyNumber()
    {
        float currentEnemyNumber = 0;
        foreach (var group in enemyGroups)
        {
            currentEnemyNumber += group.getCurrentSpawnedEnemies();
        }
        return currentEnemyNumber;
    }








}
