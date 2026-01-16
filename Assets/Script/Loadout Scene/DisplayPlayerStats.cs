using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using SQLite4Unity3d;
using System.Linq;

public class DisplayPlayerStats : MonoBehaviour
{
    private string databaseName = "PlayerDatabase.db";
    private SQLiteConnection dbConnection;

    public TMP_Text playerGemText;  // Reference to the TextMeshPro for gems
    public TMP_Text playerGoldText; // Reference to the TextMeshPro for gold
    public TMP_Text playerHealthText;
    public TMP_Text playerRegenText;
    public TMP_Text playerMovespeedText;
    public TMP_Text playerDamageText;
    public TMP_Text playerArmorText;
    public TMP_Text playerPickUpRadText;
    public TMP_Text playerEquippedWeaponText; 

    // Start is called before the first frame update
    void Start() {
        // Get the path to the database
        string path = System.IO.Path.Combine(Application.persistentDataPath, databaseName);

        // Open the SQLite connection
        dbConnection = new SQLiteConnection(path, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.FullMutex);

        // Load the player data and update the TextMeshPro components
        LoadPlayerData();
    }
    void Update() {
        LoadPlayerData();

    }

    void LoadPlayerData() {
        // Get the first player (assuming only one player exists in the PlayerTable)
        var existingPlayer = dbConnection.Table<PlayerTable>().FirstOrDefault();

        if (existingPlayer != null) {
            // Set the values of PlayerGem and PlayerGold to the respective TextMeshPro components
            playerGemText.text = existingPlayer.PlayerGem.ToString();
            playerGoldText.text = existingPlayer.PlayerGold.ToString();

            var existingStats = dbConnection.Table<PlayerStats>().FirstOrDefault(s => s.PlayerId == existingPlayer.PlayerId);
            var playerWeapons = dbConnection.Table<PlayerWeapons>().FirstOrDefault();

            if (existingStats != null) {
                // Set the initialized player stats to the corresponding TextMeshPro components
                playerHealthText.text = existingStats.Health.ToString();
                playerRegenText.text = existingStats.HealthRegen.ToString() + " HP/S";
                playerMovespeedText.text = existingStats.MovementSpeed.ToString() + " M/S";

                playerDamageText.text = existingStats.Damage.ToString() + " DMG";
                playerArmorText.text = existingStats.Armor.ToString() + " ARMOR";
                playerPickUpRadText.text = existingStats.MagnetRadius.ToString() + " METERS";
                playerEquippedWeaponText.text = playerWeapons.equippedWeapon.ToString();
            } 
        }
    }

    void OnDestroy() {
        // Close the database connection when the object is destroyed
        if (dbConnection != null) {
            dbConnection.Close();
            dbConnection.Dispose();
        }
    }
}
