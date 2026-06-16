using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public static Spawner Instance { get; private set; }

    [Header("Enemy Spawning")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private List<GameObject> enemiesToSpawn;
    [SerializeField] private float riseAmount;
    [SerializeField] private int enemiesSpawned = 0;
    public int enemySpawnRequests = 0; 

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //StartCoroutine(SpawnMultipleEnemies(2));
    }

    // Update is called once per frame
    void Update()
    {

    }

    void FixedUpdate()
    {
        if(enemySpawnRequests > 0)
        {
            SpawnMultipleEnemies(enemySpawnRequests);
            enemySpawnRequests = 0;
        }
    }

    void SpawnMultipleEnemies(int numberOfEnemiesToSpawn)
    {
        for (int i = 0; i < numberOfEnemiesToSpawn; i++)
        {
            SpawnEnemy();
        }
    }

    void SpawnEnemy()
    {
        GameObject nextEnemy = enemiesToSpawn[enemiesSpawned];
        nextEnemy.SetActive(true);
        nextEnemy.GetComponent<EnemyController>().GetSpawned();

        enemiesSpawned++;
    }

}

