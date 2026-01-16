using SQLite4Unity3d;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Timeline;

public class SetPlayerName : MonoBehaviour
{
    private string databaseName = "PlayerDatabase.db";
    private SQLiteConnection dbConnection;
    public TMP_Text playerNameText;

    // Start is called before the first frame update
    void Start()
    {
        string path = System.IO.Path.Combine(Application.persistentDataPath, databaseName);
        dbConnection = new SQLiteConnection(path, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.FullMutex);

        InitializePlayerData();

        LoadPlayerName();
    }

  
    void LoadPlayerName() {
        // Query the first player name from the PlayerTable
        PlayerTable player = dbConnection.Table<PlayerTable>().FirstOrDefault();

        if (player != null) {
            Debug.Log("Loaded Player Name: " + player.PlayerName);
            playerNameText.text = player.PlayerName; // Assign to TextMeshProUGUI
        } else {
            Debug.LogWarning("No player name found in the database!");
            playerNameText.text = "Guest"; // Default text if no name is found
        }
    }

    void InitializePlayerData() {
        var existingPlayer = dbConnection.Table<PlayerTable>().FirstOrDefault();
        if (existingPlayer == null) {
            PlayerTable newPlayer = new PlayerTable {
                PlayerGem = 2000,
                PlayerGold = 2000,
                Map2Unlocked = 0,
                Map3Unlocked = 0,
                Map4Unlocked = 0,
            };
            dbConnection.Insert(newPlayer);
            existingPlayer = newPlayer;
        }

        // Check if PlayerStats already exist for the player
        var existingStats = dbConnection.Table<PlayerStats>().FirstOrDefault(s => s.PlayerId == existingPlayer.PlayerId);
        if (existingStats == null) {
            // No stats exist, so create default stats for this player
            PlayerStats newStats = new PlayerStats {
                PlayerId = existingPlayer.PlayerId,

                // actual values
                Health = 150,
                HealthRegen = 5,
                MovementSpeed = 4f,
                Damage = 10,
                Armor = 10,
                MagnetRadius = 1f,

                // levels
                HealthLevel = 1,
                HealthRegenLevel = 1,
                MovementSpeedLevel = 1,
                DamageLevel = 1,
                ArmorLevel = 1,
                MagnetRadiusLevel = 1,
            };
            dbConnection.Insert(newStats);
        }

        var existingWeapons = dbConnection.Table<PlayerWeapons>().FirstOrDefault(w => w.PlayerId == existingPlayer.PlayerId);
        if (existingWeapons == null) {
            // No weapons data exists, so create default weapons data for this player
            PlayerWeapons newWeapons = new PlayerWeapons {
                PlayerId = existingPlayer.PlayerId,
                AxeUnlocked = true,  // Axe is unlocked by default
                BoomerangUnlocked = false,
                WhipUnlocked = false,
                SwordUnlocked = false,
                equippedWeapon = "Axe"  // Set default equipped weapon as Axe
            };
            dbConnection.Insert(newWeapons);
        }

    }

    void OnDestroy() {
        // Close the database connection
        if (dbConnection != null) {
            dbConnection.Close();
            dbConnection.Dispose();
        }
    }
}
