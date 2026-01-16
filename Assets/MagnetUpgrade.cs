using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using System.Net.NetworkInformation;
using UnityEngine;
using SQLite4Unity3d;
using TMPro;
using System.Linq;
public class MagnetUpgrade : MonoBehaviour, IStats
{
    private float scaleIncrement; // Increment amount
    private int statSelectionCount;
    private string databaseName = "PlayerDatabase.db";
    private SQLiteConnection dbConnection;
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
                scaleIncrement = playerStats.MagnetRadius; // Retrieve initial damage
                Debug.Log($"Initial Scale from the database Scale: {scaleIncrement}");  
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
            scaleIncrement += 1f; 
            statSelectionCount++;
    }
    public float GetMagnetUpgrade() {
        return scaleIncrement;
    }
    public int GetAbilitySelectionCount()
    {
        Debug.Log($"Magnet selected {statSelectionCount} times.");
        return statSelectionCount;
    }


}

