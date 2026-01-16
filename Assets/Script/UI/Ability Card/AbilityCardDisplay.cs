using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AbilityCardDisplay : MonoBehaviour
{
    public AbilityCard abilitycard;

    public TextMeshProUGUI NeworUpgrade;
    public TextMeshProUGUI Description;
    public TextMeshProUGUI AbilityName;
    public Image AbilityIcon;


    [SerializeField] private float dpsIncrement = 10f; // Increment amount, configurable per card
    [SerializeField] private MonoBehaviour associatedWeapon; // Assign the weapon this card affects
    [SerializeField] private MonoBehaviour associatedStats;


    public GameObject abilityPrefab;


    public Button cardButton;  // Button to trigger the click event

    private PassiveWeapon passiveWeapon;

    [SerializeField] private ExpManager expManager;  // Reference to ExpManager to hide level-up panel
    [SerializeField] private AbilityManager abilityManager; // Reference to AbilityManager





    private void Start()
    {

        NeworUpgrade.text = abilitycard.neworupgradelabel;
        Description.text = abilitycard.description;
        AbilityName.text = abilitycard.abilityname;
        AbilityIcon.sprite = abilitycard.skillIcon;

        passiveWeapon = FindObjectOfType<PassiveWeapon>();


        if (cardButton != null)
        {
            cardButton.onClick.AddListener(OnCardClicked);
        }
    }

    private void OnCardClicked()
    {
        // Determine if the clicked card is a passive weapon or a stat
        if (abilityPrefab != null)
        {
            // Passive Weapon Logic
            if (passiveWeapon != null)
            {
                Time.timeScale = 1; // Resume the game

                // Assign the prefab to the PassiveWeapon system
                passiveWeapon.AssignAbility(abilityPrefab);
                Debug.Log($"passiveWeapon is of type: {associatedWeapon.GetType()}");


                // Check if the passive weapon implements IWeapon (for DPS increment)
                if (associatedWeapon is IWeapon weapon)
                {
                    weapon.IncrementDPS();
                    weapon.GetAbilitySelectionCount();// Increment DPS for the passive weapon
                    Debug.Log($"Passive weapon {passiveWeapon.name} upgraded! DPS increased.");
                    Debug.Log($"passiveWeapon is of type: {passiveWeapon.GetType()}");
                }
                else
                {
                    Debug.Log($"passiveWeapon is of type: {passiveWeapon.GetType()}");
                    Debug.LogWarning($"Passive weapon {passiveWeapon.name} does not support DPS increment.");
                }

                Debug.Log("Ability Prefab Passed: " + abilityPrefab.name);
                Debug.Log("Passive ability assigned to PassiveWeapon.");
            }
            else
            {
                Debug.LogError("PassiveWeapon system not found.");
            }
        }
        else
        {


            Time.timeScale = 1;

            // Stat Logic (handling stat upgrades)
            if (associatedStats != null)
            {
                // Check if the associated stats implement IStats
                if (associatedStats is IStats stats)
                {
                    // Call the UpgradeStats method for these stats
                    stats.UpgradeStats();
                    stats.GetAbilitySelectionCount();// Increment stats specific to the card
                    Debug.Log($"{abilitycard.abilityname} stats upgraded!");
                }
                else
                {
                    Debug.LogWarning($"Associated stats for {abilitycard.abilityname} do not support upgrades.");
                }
            }
            else
            {
                Debug.Log("Stat ability selected. No prefab assignment required.");
            }
        }

        // Assign the ability to an icon slot via AbilityManager
        if (abilityManager != null)
        {
            abilityManager.SelectAbility(gameObject); // Pass this card GameObject
        }

        // Hide the Level-Up panel
        if (expManager != null)
        {
            expManager.levelUpPanel.SetActive(false);
            Debug.Log("Level Up Panel should be hidden.");
        }
    }

    public int GetAbilitySelectionCount()
    {
        // Check if the associated weapon implements IWeapon
        if (associatedWeapon is IWeapon weapon)
        {
            // Return the selection count from the weapon
            return weapon.GetAbilitySelectionCount();
        }
        else if (associatedStats is IStats stats) // Check if the associated stats implement IStats
        {
            // Return the selection count from the stats
            return stats.GetAbilitySelectionCount();
        }
        else
        {
            // Log warnings for cases where neither weapon nor stats implement the required interface
            if (associatedWeapon == null && associatedStats == null)
            {
                Debug.LogWarning($"Neither associated weapon nor stats are assigned for {abilitycard.abilityname}");
            }
            else if (associatedWeapon != null)
            {
                Debug.LogWarning($"Associated weapon does not implement IWeapon for {abilitycard.abilityname}");
            }
            else if (associatedStats != null)
            {
                Debug.LogWarning($"Associated stats do not implement IStats for {abilitycard.abilityname}");
            }

            // Return 0 if no valid ability count is available
            return 0;
        }
    }





}
    