using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using System.Text.RegularExpressions;
using UnityEngine;
using SQLite4Unity3d;
using TMPro;
using System.Linq;

public class SpeedUpgrade : MonoBehaviour, IStats
{
    private string databaseName = "PlayerDatabase.db";
    private SQLiteConnection dbConnection;
    private int statSelectionCount;
    private float Ms;
    public void Start()
    {
        // Open the database connection
        string path = System.IO.Path.Combine(Application.persistentDataPath, databaseName);
        dbConnection = new SQLiteConnection(path, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.FullMutex);

        // Get the player's damage from the database
        PlayerTable playerTable = dbConnection.Table<PlayerTable>().FirstOrDefault();
        if (playerTable != null)
        {
            PlayerStats playerStats = dbConnection.Table<PlayerStats>().FirstOrDefault(pw => pw.PlayerId == playerTable.PlayerId);
            if (playerStats != null)
            {
                Ms = playerStats.MovementSpeed; // Retrieve initial damage
                Debug.Log($"Initial damage from the database MS: {Ms}");
            }
            else
            {
                Debug.LogError("PlayerStats not found in the database.");
            }
        }
        else
        {
            Debug.LogError("PlayerTable not found in the database.");
        }
    }

    public void UpgradeStats()
    {
        Ms += 0.5f;
        statSelectionCount++;
        Debug.Log("Speed na upgrade! ito na ang bago mong speed: " + Ms);

    }

    public int GetAbilitySelectionCount()
    {
        Debug.Log($"Speed selected {statSelectionCount} times.");
        return statSelectionCount;
    }


    public float GetMs() { 
        return Ms;
    }
    
}
