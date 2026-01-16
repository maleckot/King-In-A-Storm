using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossSpawnerManager : MonoBehaviour
{
    public GameObject[] bossSpawners;       // Array of spawners for bosses
    public GameObject[] bossPrefabs;       // Array of boss prefabs
    public Transform player;               // Reference to the player
    private float bossSpawnInterval = 180f; // Fixed spawn interval for bosses

    private void Start()
    {
        // Call the method repeatedly to spawn bosses at fixed intervals
        InvokeRepeating("SpawnBossAtRandomSpawner", 0f, bossSpawnInterval);
    }

    void SpawnBossAtRandomSpawner()
    {
        if (bossSpawners.Length == 0 || bossPrefabs.Length == 0)
        {
            Debug.LogWarning("No boss spawners or boss prefabs available!");
            return; // Exit if no spawners or prefabs are set
        }

        // Pick a random spawner and a random boss prefab
        GameObject randomSpawner = bossSpawners[Random.Range(0, bossSpawners.Length)];
        GameObject randomBossPrefab = bossPrefabs[Random.Range(0, bossPrefabs.Length)];

        // Log the selected spawner and boss prefab
        Debug.Log($"Spawning boss {randomBossPrefab.name} at spawner: {randomSpawner.name}");

        // Spawn the random boss at the random spawner's position
        GameObject boss = Instantiate(randomBossPrefab, randomSpawner.transform.position, Quaternion.identity);

        // Attach the player to the boss's controller if the component exists
        BossController bossScript = boss.GetComponent<BossController>();
        if (bossScript != null)
        {
            bossScript.player = player; // Set the player target
            Debug.Log($"Boss {randomBossPrefab.name} is targeting the player.");
        }
        else
        {
            Debug.LogError($"Spawned boss {randomBossPrefab.name} is missing a BossController script!");
        }
    }
}
