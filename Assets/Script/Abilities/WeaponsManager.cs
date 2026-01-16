using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;
using SQLite4Unity3d;
using System.Linq;

public class WeaponsManager : MonoBehaviour
{
    [SerializeField] Transform weaponObjectsContainer;
    [SerializeField] List<WeaponData> allWeaponData;
    private string databaseName = "PlayerDatabase.db";
    private SQLiteConnection dbConnection;
    private string selectedWeapon;

    private void Start()
    {
        string path = System.IO.Path.Combine(Application.persistentDataPath, databaseName);
        dbConnection = new SQLiteConnection(path, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.FullMutex);

        // Set the selectedWeapon from the database
        LoadEquippedWeapon();

        // Instantiate the weapon GameObject
        InstantiateWeapon();
    }

    private void LoadEquippedWeapon()
    {
        PlayerTable playerTable = dbConnection.Table<PlayerTable>().FirstOrDefault();
        PlayerWeapons playerWeapons = dbConnection.Table<PlayerWeapons>().FirstOrDefault(pw => pw.PlayerId == playerTable.PlayerId);

        if (playerWeapons != null)
        {
            selectedWeapon = playerWeapons.equippedWeapon;
        }
        else
        {
            Debug.LogError("PlayerWeapons not found for this player.");
        }
    }

    private void InstantiateWeapon()
    {
        // Find the corresponding weapon data based on selectedWeapon
        WeaponData startingWeapon = allWeaponData.FirstOrDefault(weapon => weapon.weaponName == selectedWeapon);

        if (startingWeapon != null)
        {
            // Instantiate the weapon GameObject
            Instantiate(startingWeapon.weaponBasePrefab, weaponObjectsContainer);
            Debug.Log($"Instantiated Weapon: {startingWeapon.weaponName}");
        }
        else
        {
            Debug.LogWarning($"Weapon not found for name: {selectedWeapon}");
        }
    }
}