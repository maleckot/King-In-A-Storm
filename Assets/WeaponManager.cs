using System.Collections.Generic;
using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    [System.Serializable]
    public class WeaponStats
    {
        public string weaponName;
        public float minDPS;
        public float maxDPS;
        [HideInInspector] public float currentDPS; // Track the current DPS
    }

    [Header("Weapon List")]
    public List<WeaponStats> weapons; // List of weapons and their stats

    private void Start()
    {
        // Initialize the currentDPS for all weapons when the game starts
        foreach (var weapon in weapons)
        {
            weapon.currentDPS = Random.Range(weapon.minDPS, weapon.maxDPS);
        }
    }

    public float GetWeaponDPS(string weaponName)
    {
        WeaponStats weapon = weapons.Find(w => w.weaponName == weaponName);
        if (weapon != null)
        {
            // Update the current DPS if needed, based on min and max range
            weapon.currentDPS = Random.Range(weapon.minDPS, weapon.maxDPS);
            return weapon.currentDPS; // Return the current DPS
        }
        else
        {
            Debug.LogWarning($"Weapon {weaponName} not found!");
            return 0f; // Return 0 if the weapon is not found
        }
    }
}
