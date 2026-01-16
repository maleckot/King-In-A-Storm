using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnerManager : MonoBehaviour
{
    public GameObject[] spawners;           // Array of spawners
    public GameObject[] enemyPrefabs;      // Array of enemy prefabs
    public Transform player;               // Reference to the player
    private float spawnInterval = 2f;       // Interval between spawns
    private float spawnIntervalIncrement = -0.25f;

    private void Start()
    {
        // Call the method repeatedly to spawn enemies at intervals
        InvokeRepeating("SpawnEnemyAtRandomSpawner", 0f, spawnInterval);
        StartCoroutine(IncrementSpawnRate());
    }

    void SpawnEnemyAtRandomSpawner()
    {
        if (spawners.Length == 0 || enemyPrefabs.Length == 0) return; // Safety check

        // Pick a random spawner and a random enemy prefab
        GameObject randomSpawner = spawners[Random.Range(0, spawners.Length)];
        GameObject randomEnemyPrefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];

        // Log the selected spawner and enemy prefab
        Debug.Log($"Spawning {randomEnemyPrefab.name} at spawner: {randomSpawner.name}");

        // Spawn the random enemy at the random spawner's position
        GameObject enemy = Instantiate(randomEnemyPrefab, randomSpawner.transform.position, Quaternion.identity);

        // Assign the player to the enemy's script (if the enemy script exists)
        Enemy enemyScript = enemy.GetComponent<Enemy>();
        if (enemyScript != null)
        {
            enemyScript.player = player;  // Set the player target
        }
        
    }

    private IEnumerator IncrementSpawnRate()
    {
        while (true)
        {
            yield return new WaitForSeconds(120f); // Wait for 1 minute

            // Decrease the spawn interval but ensure it doesn't go below a safe threshold
            float newInterval = spawnInterval + spawnIntervalIncrement;
            if (newInterval > 0)
            {
                spawnInterval = newInterval;
            }
            else
            {
                Debug.LogWarning("Spawn interval adjustment prevented from falling below 0.");
            }

            // Update the spawn interval in InvokeRepeating
            CancelInvoke("SpawnEnemyAtRandomSpawner");
            InvokeRepeating("SpawnEnemyAtRandomSpawner", 0f, spawnInterval);

            Debug.Log($"Spawn interval updated to: {spawnInterval}s");
        }
    }
}
