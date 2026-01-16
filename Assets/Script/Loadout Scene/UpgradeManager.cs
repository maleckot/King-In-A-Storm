using SQLite4Unity3d;
using UnityEngine;
using TMPro;
using System.Linq;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UpgradeManager : MonoBehaviour
{
    private string databaseName = "PlayerDatabase.db";
    private SQLiteConnection dbConnection;
    public TMP_Text playerGemText;
    public TMP_Text playerGoldText;
    public UpgradeProgress upgradeProgress;
    public Button upgradeButton;
    public TMP_Text upgradeButtonText;
    public TMP_Text armorCost;
    public TMP_Text hasteCost;
    public TMP_Text regenCost;
    public TMP_Text healthCost;
    public TMP_Text damageCost;
    public TMP_Text magnetCost;

    public TMP_Text armorValue;
    public TMP_Text hasteValue;
    public TMP_Text regenValue;
    public TMP_Text healthValue;
    public TMP_Text damageValue;
    public TMP_Text magnetValue;

    public TMP_Text armorDesc;
    public TMP_Text hasteDesc;
    public TMP_Text regenDesc;
    public TMP_Text healthDesc;
    public TMP_Text damageDesc;
    public TMP_Text magnetDesc;

    private DisplayUpgradableStat displayUpgradableStat;
    public static UpgradeManager Instance { get; private set; }

    private string selectedStat;
    private int armorLevel;
    private int healthRegenLevel;
    private int healthLevel;
    private int magnetRadiusLevel;
    private int movementSpeedLevel;
    private int strengthLevel;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        InitializeDatabaseConnection();
        RetrieveStatLevel();
        RetrieveStatValue();
        InitializeUI();
    }

    private void InitializeDatabaseConnection()
    {
        string path = System.IO.Path.Combine(Application.persistentDataPath, databaseName);
        dbConnection = new SQLiteConnection(path, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.FullMutex);
    }

    private void InitializeUI()
    {
        // Reassign or check references
        if (playerGemText == null || playerGoldText == null || upgradeProgress == null)
        {
            playerGemText = GameObject.Find("NumOfGems").GetComponent<TMP_Text>();
            playerGoldText = GameObject.Find("NumOfGold").GetComponent<TMP_Text>();
            upgradeProgress = GetComponent<UpgradeProgress>();
        }

        // Initialize progress UI
        upgradeProgress.UpdateStatProgress("Armor", armorLevel);
        upgradeProgress.UpdateStatProgress("Regeneration", healthRegenLevel);
        upgradeProgress.UpdateStatProgress("Health", healthLevel);
        upgradeProgress.UpdateStatProgress("Haste", movementSpeedLevel);
        upgradeProgress.UpdateStatProgress("Strength", strengthLevel);
        upgradeProgress.UpdateStatProgress("Magnet", magnetRadiusLevel);
        UpdateStatCosts();
    }

    public void SetSelectedStat(string statName)
    {
        selectedStat = statName;
        Debug.Log($"Selected Stat set to: {selectedStat}");
    }

    public string GetSelectedStat() => selectedStat;

    public void onUpgradeButtonClicked() {
        var existingPlayer = dbConnection.Table<PlayerTable>().FirstOrDefault();
        var existingStats = dbConnection.Table<PlayerStats>().FirstOrDefault(s => s.PlayerId == existingPlayer.PlayerId);

        if (existingPlayer != null && existingStats != null && !string.IsNullOrEmpty(selectedStat)) {
            int currentLevel = GetStatLevel(selectedStat);
            int upgradeCost = 200 + (50 * (currentLevel - 1));

            if (existingPlayer.PlayerGold >= upgradeCost && currentLevel < 5) {
                // Increase the stat level
                currentLevel++;
                SetStatLevel(selectedStat, existingStats, currentLevel);

                // Deduct the cost and update player gold
                existingPlayer.PlayerGold -= upgradeCost;
                dbConnection.Update(existingPlayer);

                // Update the stat progress and the cost for the stat
                dbConnection.Update(existingStats);

                // Update UI
                Debug.Log($"{selectedStat} leveled up!");
            } else  {
                Debug.Log(currentLevel >= 5 ? $"{selectedStat} is already maxed out!" : $"Not enough gold for {selectedStat} upgrade.");
            }

            if (existingPlayer.PlayerGold < upgradeCost) {
                upgradeButtonText.text = "not enough gold";
                upgradeButtonText.color = new Color(upgradeButtonText.color.r, upgradeButtonText.color.g, upgradeButtonText.color.b, 0.25f);
                upgradeButton.interactable = false;
            }
        }

        RetrieveStatLevel();
        RetrieveStatValue();     
        InitializeUI();
    }

    public int GetStatLevel(string statName)
    {
        var existingPlayer = dbConnection.Table<PlayerTable>().FirstOrDefault();
        if (existingPlayer == null) return 0;

        var existingStats = dbConnection.Table<PlayerStats>().FirstOrDefault(s => s.PlayerId == existingPlayer.PlayerId);
        if (existingStats == null) return 0;

        return statName switch
        {
            "Armor" => existingStats.ArmorLevel,
            "Haste" => existingStats.MovementSpeedLevel,
            "Strength" => existingStats.DamageLevel,
            "Health" => existingStats.HealthLevel,
            "Regeneration" => existingStats.HealthRegenLevel,
            "Magnet" => existingStats.MagnetRadiusLevel,
            _ => 0,
        };
    }

    private void SetStatLevel(string statName, PlayerStats stats, int level)
    {
        switch (statName)
        {
            case "Armor":
                stats.ArmorLevel = level;
                stats.Armor += 2;
                break;
            case "Haste":
                stats.MovementSpeedLevel = level;
                stats.MovementSpeed += 1;
                break;
            case "Strength":
                stats.DamageLevel = level;
                stats.Damage += 2;
                break;
            case "Health":
                stats.HealthLevel = level;
                stats.Health += 5;
                break;
            case "Regeneration":
                stats.HealthRegenLevel = level;
                stats.HealthRegen += 1;
                break;
            case "Magnet":
                stats.MagnetRadiusLevel = level;
                stats.MagnetRadius += 1;
                break;
        }
    }

    private void RetrieveStatLevel()
    {
        var existingPlayer = dbConnection.Table<PlayerTable>().FirstOrDefault();
        if (existingPlayer == null) return;

        var existingStats = dbConnection.Table<PlayerStats>().FirstOrDefault(s => s.PlayerId == existingPlayer.PlayerId);
        if (existingStats == null) return;

        armorLevel = existingStats.ArmorLevel;
        healthRegenLevel = existingStats.HealthRegenLevel;
        healthLevel = existingStats.HealthLevel;
        magnetRadiusLevel = existingStats.MagnetRadiusLevel;
        movementSpeedLevel = existingStats.MovementSpeedLevel;
        strengthLevel = existingStats.DamageLevel;
    }

    private void RetrieveStatValue() {
        // retrieve stat value here, set it to the tmp text
        var existingPlayer = dbConnection.Table<PlayerTable>().FirstOrDefault();
        if (existingPlayer == null)
            return;

        var existingStats = dbConnection.Table<PlayerStats>().FirstOrDefault(s => s.PlayerId == existingPlayer.PlayerId);
        if (existingStats == null)
            return;

        // Set the values to the respective TMP_Text components
        armorValue.text = existingStats.ArmorLevel >= 5 ? "MAX" : $"{existingStats.Armor} +2";
        hasteValue.text = existingStats.MovementSpeedLevel >= 5 ? "MAX" : $"{existingStats.MovementSpeed} +1";
        regenValue.text = existingStats.HealthRegenLevel >= 5 ? "MAX" : $"{existingStats.HealthRegen} +1";
        healthValue.text = existingStats.HealthLevel >= 5 ? "MAX" : $"{existingStats.Health} +5";
        damageValue.text = existingStats.DamageLevel >= 5 ? "MAX" : $"{existingStats.Damage} +2";
        magnetValue.text = existingStats.MagnetRadiusLevel >= 5 ? "MAX" : $"{existingStats.MagnetRadius} +1";

        // STAT UPGRADE DESCRIPTIONS PALITAN WHATEVER IF NEEDED
        armorDesc.text = $"Armor lowers the damage the player takes, decreasing it by {existingStats.Armor}. Upgrade armor by +2 per rank (maximum of 18)";
        hasteDesc.text = $"Haste determines the speed at which the player moves across the map. Upgrade haste by +1 per rank (maximum of 5)";
        regenDesc.text = $"Regeneration determines the rate at which health points can be regained passively by time. Upgrade regeneration by +1 per rank (maximum of 9)";
        healthDesc.text = $"Maximum health determines the players maximum amount of hit points. Upgrade max health by +5 per rank (maximum of 170)";
        damageDesc.text = $"Inflicted damage done by the player towards enemies. Upgrade inflicted damage by +2 per rank (maximum of 18)";
        magnetDesc.text = $"Magnet determines the range at which the player can pick up items such as experience points, gold and gems, and healing hearts. Upgrade magnet range by +1 per rank (maximum of 5)";     
    }

    private void UpdateStatCosts() {
        // Update the cost text fields based on the stat levels
        armorCost.text = armorLevel >= 5 ? "MAX" : GetUpgradeCost(armorLevel).ToString() + "G";
        hasteCost.text = movementSpeedLevel >= 5 ? "MAX" : GetUpgradeCost(movementSpeedLevel).ToString() + "G";
        regenCost.text = healthRegenLevel >= 5 ? "MAX" : GetUpgradeCost(healthRegenLevel).ToString() + "G";
        healthCost.text = healthLevel >= 5 ? "MAX" : GetUpgradeCost(healthLevel).ToString() + "G";
        damageCost.text = strengthLevel >= 5 ? "MAX" : GetUpgradeCost(strengthLevel).ToString() + "G";
        magnetCost.text = magnetRadiusLevel >= 5 ? "MAX" : GetUpgradeCost(magnetRadiusLevel).ToString() + "G";
    }

    private int GetUpgradeCost(int level) {
        return 200 + 50 * (level - 1);
    }

    private void OnDestroy()
    {
        if (dbConnection != null)
        {
            dbConnection.Close();
            dbConnection.Dispose();
        }
    }
}