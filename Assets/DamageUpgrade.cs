using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SQLite4Unity3d;
using TMPro;
using System.Linq;

public class DamageUpgrade : MonoBehaviour, IStats
{
    private string databaseName = "PlayerDatabase.db";
    private SQLiteConnection dbConnection;
    private int Damage;
    private int statSelectionCount;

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
                Damage = playerStats.Damage; // Retrieve initial damage
                Debug.Log($"Initial damage from the database: {Damage}");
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
        // Increment damage by 10 for every upgrade
        Damage += 2;
        statSelectionCount++;
        Debug.Log($"Damage upgraded! New damage: {Damage}");
    }

    public int GetAbilitySelectionCount()
    {
        Debug.Log($"Damage selected {statSelectionCount} times.");
        return statSelectionCount;
    }
    public int GetDamage()
    {
        return Damage;
    }
}
