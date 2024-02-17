using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.RegularExpressions;
using Unity.VisualScripting;
using UnityEngine;

public class EnemySpawn : MonoBehaviour
{
    public List<WaveScriptableObject> waves;
    [SerializeField] private WaveScriptableObject currentWave;
    private float waveTimer;

    private float spawnTimer;
    public int spawnOffset;

    private Camera cam;
    private float cameraHeight;
    private float cameraWidth;

    public static List<GameObject> enemies;

    // Awake called before Start
    private void Awake()
    {
        currentWave = waves[0];
        enemies = new List<GameObject>();
    }

    // Start is called before the first frame update
    void Start()
    {
        cam = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
        cameraHeight = cam.orthographicSize * 2;
        cameraWidth = cameraHeight * cam.aspect;

        foreach(WaveScriptableObject wave in waves)
        {
            wave.calculateTotalEnemyNumber();
        }

        spawnTimer = 0;
        waveTimer = 0;

        currentWave = waves[0];
    }

    // Update is called once per frame
    void Update()
    {
        //WAVE
        waveTimer += Time.deltaTime;
        currentWave = waves[(int)(waveTimer / 60)];
        
        //SPAWN
        spawnTimer += Time.deltaTime;
        if (spawnTimer >= currentWave.spawnInterval)
        {
            spawnTimer = 0;
            if(currentWave.totalEnemyNumber > currentWave.calculateCurrentEnemyNumber())
            {
                spawn();
            }
        }

    }

    private void spawn()
    {
        foreach (EnemyGroupScriptableObject enemyGroup in currentWave.enemyGroups)
        {
            
            int numberOfEnemySpawning = 0;

            while (numberOfEnemySpawning < enemyGroup.spawningEnemyNumber && enemyGroup.maxSpawnedEnemies > enemyGroup.getCurrentSpawnedEnemies())//tant que l'on a pas fait spawn "spawningEnemyNumber" ennemis et qu'on a pas atteint le nombre max on continue
            {
                GameObject enemySpawned = Instantiate(enemyGroup.preFab, generateSpawnPosition(),Quaternion.identity);
                enemySpawned.GetComponent<EnemyStatus>().setGroupParent(enemyGroup);

                numberOfEnemySpawning++;
                enemyGroup.addEnemy(enemySpawned);

                enemies.Add(enemySpawned);
            }
        }

    }

    private Vector3 generateSpawnPosition()
    {

        Vector3 camCenter = cam.GetComponent<cameraMovement>().getCamTarget();
        Vector3 spawnPosition = Vector3.zero;
        int randomRegion = Random.Range(0,4);
        switch (randomRegion)
        {
            case 0: spawnPosition = new Vector3(Random.Range(camCenter.x - cameraWidth / 2f, camCenter.x + cameraWidth / 2f), camCenter.y + spawnOffset + cameraHeight/2f); break; //haut
            case 1: spawnPosition = new Vector3(Random.Range(camCenter.x - cameraWidth / 2f, camCenter.x + cameraWidth / 2f), camCenter.y - spawnOffset - cameraHeight/2f); break; //bas
            case 2: spawnPosition = new Vector3(camCenter.x + spawnOffset + cameraWidth / 2f, Random.Range(camCenter.y - cameraHeight / 2f, camCenter.y + cameraHeight / 2f)); break; //droite
            case 3: spawnPosition = new Vector3(camCenter.x - spawnOffset - cameraWidth / 2f, Random.Range(camCenter.y - cameraHeight / 2f, camCenter.y + cameraHeight / 2f)); break; //gauche
        }

        return spawnPosition;
    }

    public WaveScriptableObject getCurrentWave()
    {
        return this.currentWave;
    }

    
}
