using System.Collections;
using UnityEngine;

public class MineSpawner : MonoBehaviour
{
    public static MineSpawner Instance { get; private set; }
    public GameObject minePrefab; // Reference to the mine prefab
    public float SpawnInterval = 5f;

    public Transform player; // Reference to the player's transform

    private void Start()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); 
            return;
        }
        Instance = this;


        if (player == null)
        {
            Debug.LogError("Player transform is not assigned in the inspector.");
            return;
        }
        StartCoroutine(SpawnMines());
    }

    private IEnumerator SpawnMines()
    {
        while (true)
        {
            // Calculate next spawn time
            yield return new WaitForSeconds(SpawnInterval);

            // Instantiate the mine at the player's position
            Instantiate(minePrefab, player.position, Quaternion.identity);
        }
    }

    public void DecreaseSpawnInterval(float decrement)
    {
        SpawnInterval = Mathf.Max(0.5f, SpawnInterval - decrement); // Ensure it doesn't go below a minimum value
        Debug.Log($"Spawn Interval decreased to: {SpawnInterval}");
    }
}