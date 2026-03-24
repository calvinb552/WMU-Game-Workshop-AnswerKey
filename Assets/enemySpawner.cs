using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private float spawnDelay = 1f;       // delay between each enemy spawning in a wave
    [SerializeField] private int enemiesPerWave = 3;
    [SerializeField] private int maxWaves = -1;           // -1 = infinite waves

    private Transform[] spawnPoints;
    private List<GameObject> activeEnemies = new List<GameObject>();
    private int currentWave = 0;
    private bool spawning = false;

    void Start()
    {
        // collect all objects tagged "enemySpawner" as spawn points
        GameObject[] spawners = GameObject.FindGameObjectsWithTag("enemySpawner");
        spawnPoints = new Transform[spawners.Length];
        for (int i = 0; i < spawners.Length; i++)
            spawnPoints[i] = spawners[i].transform;

        if (spawnPoints.Length == 0)
        {
            Debug.LogWarning("No GameObjects with tag 'enemySpawner' found!");
            return;
        }

        StartCoroutine(SpawnWave());
    }

    void Update()
    {
        // clean up destroyed enemies from the list
        activeEnemies.RemoveAll(e => e == null);

        // if all enemies are dead and we're not already spawning, start next wave
        if (!spawning && activeEnemies.Count == 0 && currentWave > 0)
        {
            if (maxWaves == -1 || currentWave < maxWaves)
                StartCoroutine(SpawnWave());
        }
    }

    IEnumerator SpawnWave()
{
    spawning = true;
    currentWave++;
    Debug.Log("Spawning wave " + currentWave);

    int toSpawn = enemiesPerWave + (currentWave - 1);
    for (int i = 0; i < toSpawn; i++)
    {
        int randomIndex = Random.Range(0, spawnPoints.Length);
        GameObject enemy = Instantiate(enemyPrefab, spawnPoints[randomIndex].position, Quaternion.identity);
        activeEnemies.Add(enemy);
        yield return new WaitForSeconds(spawnDelay);
    }

    spawning = false;
}

    void ShuffleSpawnPoints()
    {
        for (int i = spawnPoints.Length - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (spawnPoints[i], spawnPoints[j]) = (spawnPoints[j], spawnPoints[i]);
        }
    }
}