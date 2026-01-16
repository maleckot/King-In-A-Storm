using SQLite4Unity3d;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using TMPro;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UpgradeSelector : MonoBehaviour, IPointerClickHandler {
    private Image[] images;
    private TextMeshProUGUI[] textMeshes;
    private static List<UpgradeSelector> allPrefabs = new List<UpgradeSelector>();
    public Button upgradeButton;
    public TMP_Text upgradeButtonText;
    private string databaseName = "PlayerDatabase.db";
    private SQLiteConnection dbConnection;
    private int maxAllowedLevel;
    public TextMeshProUGUI description;

    void Start() {
        // Adjust alpha for the description with a slight offset (if desired)
        if (description != null) // Ensure the description is valid
        {
            Color descColor = description.color;
            descColor.a = Mathf.Clamp01(1 - 0.7f); // Example offset adjustment
            description.color = descColor;
        }

        string path = System.IO.Path.Combine(Application.persistentDataPath, databaseName);
        dbConnection = new SQLiteConnection(path, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.FullMutex);
        images = GetComponentsInChildren<Image>();
        textMeshes = GetComponentsInChildren<TextMeshProUGUI>();

        if (!allPrefabs.Contains(this)) {
            allPrefabs.Add(this);
        }
        SetAlpha(.25f);

        upgradeButton.interactable = false;
        upgradeButtonText.color = new Color(upgradeButtonText.color.r, upgradeButtonText.color.g, upgradeButtonText.color.b, 0.25f);
        DetermineMaxAllowedLevel();
      
    }
    //void Update()
    //{
    //    // Adjust alpha for the description with a slight offset (if desired)
    //    if (description != null) // Ensure the description is valid
    //    {
    //        Color descColor = description.color;
    //        descColor.a = Mathf.Clamp01(1 - 0.7f); // Example offset adjustment
    //        description.color = descColor;
    //    }
    //}

    void OnDestroy() {
        // Remove this instance from the static list when it is destroyed
        allPrefabs.Remove(this);
        if (dbConnection != null) {
            dbConnection.Close();
            dbConnection.Dispose();
        }
    }

    public void OnPointerClick(PointerEventData eventData) {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.buttonClickSFX);

        var existingPlayer = dbConnection.Table<PlayerTable>().FirstOrDefault();
        var existingStats = dbConnection.Table<PlayerStats>().FirstOrDefault(s => s.PlayerId == existingPlayer.PlayerId);

        if (existingPlayer == null || existingStats == null)
            return;

        // Recalculate the max allowed level
        DetermineMaxAllowedLevel();

        // Determine the selected stat and its level
        string statName = gameObject.name;
        UpgradeManager.Instance.SetSelectedStat(statName);
        int currentLevel = UpgradeManager.Instance.GetStatLevel(statName);

        int upgradeCost = 200 + (50 * (currentLevel - 1));

        // Check if the upgrade can proceed
        bool canUpgrade = currentLevel < maxAllowedLevel &&
                          existingPlayer.PlayerGold >= upgradeCost &&
                          currentLevel < 5;

        if (canUpgrade) {
            // Deduct gold and increase the stat level
            upgradeButtonText.text = "upgrade";
            upgradeButtonText.color = new Color(upgradeButtonText.color.r, upgradeButtonText.color.g, upgradeButtonText.color.b, 1f);

            UpgradeManager.Instance.GetStatLevel(statName); // Perform the upgrade
            currentLevel++; // Update the local level after upgrade
        } else {
            if (currentLevel >= maxAllowedLevel) {
                if (maxAllowedLevel == 1) {
                    upgradeButtonText.text = "defeat abyzath";
                    upgradeButtonText.color = new Color(upgradeButtonText.color.r, upgradeButtonText.color.g, upgradeButtonText.color.b, 0.25f);
                }
                else if (maxAllowedLevel == 2) {
                    upgradeButtonText.text = "defeat nekrothar";
                    upgradeButtonText.color = new Color(upgradeButtonText.color.r, upgradeButtonText.color.g, upgradeButtonText.color.b, 0.25f);
                }
                else if (maxAllowedLevel == 3) {
                    upgradeButtonText.text = "defeat evergale";
                    upgradeButtonText.color = new Color(upgradeButtonText.color.r, upgradeButtonText.color.g, upgradeButtonText.color.b, 0.25f);
                }
                else if (currentLevel == 5) {
                    upgradeButtonText.text = "max level";
                    upgradeButtonText.color = new Color(upgradeButtonText.color.r, upgradeButtonText.color.g, upgradeButtonText.color.b, 0.25f);
                }
                else {
                    upgradeButtonText.text = "defeat map";
                    upgradeButtonText.color = new Color(upgradeButtonText.color.r, upgradeButtonText.color.g, upgradeButtonText.color.b, 0.25f);
                }
            } else if (existingPlayer.PlayerGold < upgradeCost) {
                upgradeButtonText.text = "not enough gold";
                upgradeButtonText.color = new Color(upgradeButtonText.color.r, upgradeButtonText.color.g, upgradeButtonText.color.b, 0.25f);
            }
        }

        // Update button interactivity and color
        upgradeButton.interactable = canUpgrade;


        // Reset alpha for all prefabs
        foreach (UpgradeSelector prefab in allPrefabs.ToArray()) {
            if (prefab != null) {
                prefab.SetAlpha(0.25f);
            }
        }
        SetAlpha(1f);
    }

    public void OnUpgradeButtonClick() {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.unlockupgradeButtonSFX);
        var selectedStat = UpgradeManager.Instance.GetSelectedStat(); // Get the current selected stat (for example, "Health", "Strength", etc.)
        CheckStatUpgrade(selectedStat);
    }

    public void CheckStatUpgrade(string statName) {
        var existingPlayer = dbConnection.Table<PlayerTable>().FirstOrDefault();
        if (existingPlayer == null)
            return;

        // Get the current stat level from the UpgradeManager for the selected stat
        int currentLevel = UpgradeManager.Instance.GetStatLevel(statName);
        int upgradeCost = 200 + (50 * (currentLevel - 1));

        // Determine the max allowed level based on the map unlock status
        DetermineMaxAllowedLevel();

        // Set the button text based on the player's current level and max allowed level
        if (currentLevel >= maxAllowedLevel) {
            if (maxAllowedLevel == 1) {
                upgradeButtonText.text = "defeat abyzath";
                upgradeButtonText.color = new Color(upgradeButtonText.color.r, upgradeButtonText.color.g, upgradeButtonText.color.b, 0.25f);
                upgradeButton.interactable = false;
            } else if (maxAllowedLevel == 2) {
                upgradeButtonText.text = "defeat nekrothar";
                upgradeButtonText.color = new Color(upgradeButtonText.color.r, upgradeButtonText.color.g, upgradeButtonText.color.b, 0.25f);
                upgradeButton.interactable = false;
            } else if (maxAllowedLevel == 3) {
                upgradeButtonText.text = "defeat evergale";
                upgradeButtonText.color = new Color(upgradeButtonText.color.r, upgradeButtonText.color.g, upgradeButtonText.color.b, 0.25f);
                upgradeButton.interactable = false;
            } else if (currentLevel == 5) {
                upgradeButtonText.text = "max level";
                upgradeButtonText.color = new Color(upgradeButtonText.color.r, upgradeButtonText.color.g, upgradeButtonText.color.b, 0.25f);
                upgradeButton.interactable = false;
            } else if (existingPlayer.PlayerGold < upgradeCost) {
                upgradeButtonText.text = "not enough gold";
                upgradeButtonText.color = new Color(upgradeButtonText.color.r, upgradeButtonText.color.g, upgradeButtonText.color.b, 0.25f);
                upgradeButton.interactable = false;
            }
        } 
        
    }

    public void SetAlpha(float alpha)
    {
        // Clamp alpha between 0 and 1 to ensure valid values
        alpha = Mathf.Clamp01(alpha);

        // Set alpha for all Image components
        foreach (Image img in images)
        {
            if (img != null) // Ensure the Image component is still valid
            {
                Color color = img.color;
                color.a = alpha;
                img.color = color;
            }
        }

        // Set alpha for all TextMeshProUGUI components
        foreach (TextMeshProUGUI tmp in textMeshes)
        {
            if (tmp != null) // Ensure the TMP component is still valid
            {
                Color color = tmp.color;
                color.a = alpha;
                tmp.color = color;
            }
        }
        // Adjust alpha for the description with a slight offset (if desired)
        if (description != null) // Ensure the description is valid
        {
            Color descColor = description.color;
            descColor.a = Mathf.Clamp01(1 - 0.7f); // Example offset adjustment
            description.color = descColor;
        }
    }


    public void SetAlphaForSelectedPrefab() {
        // Set alpha for this prefab to 1 to simulate selection
        SetAlpha(1f);
    }

    public void RefreshUpgradeState() {
        DetermineMaxAllowedLevel();

        // Update UI for all selectors
        foreach (var selector in allPrefabs) {
            selector?.RefreshButtonState();
        }
    }


    public void RefreshButtonState() {
        var existingPlayer = dbConnection.Table<PlayerTable>().FirstOrDefault();
        var existingStats = dbConnection.Table<PlayerStats>().FirstOrDefault(s => s.PlayerId == existingPlayer.PlayerId);

        if (existingPlayer == null || existingStats == null)
            return;

        string statName = gameObject.name;
        int currentLevel = UpgradeManager.Instance.GetStatLevel(statName);
        int upgradeCost = 200 + (50 * (currentLevel - 1));

        // Recalculate button state
        bool canUpgrade = currentLevel < maxAllowedLevel &&
                          existingPlayer.PlayerGold >= upgradeCost &&
                          currentLevel < 5;

        upgradeButton.interactable = canUpgrade;
    }

    private void DetermineMaxAllowedLevel() {
        var existingPlayer = dbConnection.Table<PlayerTable>().FirstOrDefault();
        if (existingPlayer == null) {
            maxAllowedLevel = 0; // Default to no upgrades allowed if player data is missing
            return;
        }

        if (existingPlayer.Map4Unlocked == 1) {
            maxAllowedLevel = 5;
        } else if (existingPlayer.Map3Unlocked == 1) {
            maxAllowedLevel = 3;
        } else if (existingPlayer.Map2Unlocked == 1) {
            maxAllowedLevel = 2;
        } else {
            maxAllowedLevel = 1; // Map 1 undefeated; no upgrades allowed
        }
    }
}
