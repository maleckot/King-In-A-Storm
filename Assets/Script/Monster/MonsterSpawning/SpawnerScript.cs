using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnerScript : MonoBehaviour
{

    //public GameObject enemyPrefab;
    public Transform player;
    public float spawnInterval;
    public float moveSpeed;

    [SerializeField] // Makes the list visible in the Inspector
    private List<GameObject> enemies = new List<GameObject>();

    void Start()
    {
        // Optionally, add enemies already in the scene to the list at the start
        foreach (GameObject enemy in GameObject.FindGameObjectsWithTag("Monster"))
        {
            enemies.Add(enemy);
        }

        InvokeRepeating("AssignTargetToEnemies", 0f, spawnInterval);
    }

    void AssignTargetToEnemies()
    {
        // Assign target and movement properties to all enemies
        foreach (GameObject enemy in enemies)
        {
            if (enemy != null) // Ensure the enemy still exists
            {
                Enemy enemyScript = enemy.GetComponent<Enemy>();
                if (enemyScript != null)
                {
                    enemyScript.player = player; // Assign the player as the target
                    enemyScript.moveSpeed = moveSpeed; // Set the move speed
                }
            }
        }
    }

    /*void SpawnEnemy()
    {
        GameObject enemy = Instantiate(enemyPrefab, transform.position, Quaternion.identity);

        Enemy enemyScript = enemy.GetComponent<Enemy>();
        enemyScript.player = player;
        enemyScript.moveSpeed = moveSpeed;
    }*/

    
}
