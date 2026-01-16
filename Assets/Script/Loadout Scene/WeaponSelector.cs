using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SQLite4Unity3d;
using System.Linq;
using static Unity.Burst.Intrinsics.X86.Avx;

public class WeaponSelector : MonoBehaviour {
    private string[] weapons = { "Axe", "Boomerang", "Whip", "Sword" };
    private string selectedWeapon;

    public TMP_Text playerGemText;  
    public TMP_Text playerGoldText;

    public Button axeButton;
    public Button boomerangButton;
    public Button whipButton;
    public Button swordButton;
    public Button equipButton;
    public TextMeshProUGUI equipButtonText;

    public GameObject axeDesc, BoomerangDesc, whipDesc, swordDesc;
    public GameObject axeUnlocked;
    public GameObject boomerangLocked, boomerangUnlocked, boomerangUnlockLabel, boomerangGem, boomerangGemIcon;
    public GameObject whipLocked, whipUnlocked, whipUnlockLabel, whipGem, whipGemIcon;
    public GameObject swordLocked, swordUnlocked, swordUnlockLabel, swordGem, swordGemIcon;
    public Image axeImage, boomerangImage, whipImage, swordImage;

    private string databaseName = "PlayerDatabase.db";
    private SQLiteConnection dbConnection;

    // Start is called before the first frame update
    void Start()
    {
        string path = System.IO.Path.Combine(Application.persistentDataPath, databaseName);
        dbConnection = new SQLiteConnection(path, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.FullMutex);
        LoadWeaponStates();

        SetAlpha(axeImage, 0.25f);
        SetAlpha(boomerangImage, 0.25f);
        SetAlpha(whipImage, 0.25f);
        SetAlpha(swordImage, 0.25f);
    }

    void LoadWeaponStates() {
        PlayerTable playerTable = dbConnection.Table<PlayerTable>().FirstOrDefault();  // Assuming PlayerId = 1 for now
        PlayerWeapons playerWeapons = dbConnection.Table<PlayerWeapons>().FirstOrDefault(pw => pw.PlayerId == playerTable.PlayerId);

        // Update button states based on unlocked weapons
        if (playerWeapons != null) {
            // Check if the weapon is unlocked and set the UI accordingly
            SetWeaponState("Boomerang", playerWeapons.BoomerangUnlocked, boomerangImage, boomerangButton, boomerangLocked, boomerangUnlocked);
            SetWeaponState("Whip", playerWeapons.WhipUnlocked, whipImage, whipButton, whipLocked, whipUnlocked);
            SetWeaponState("Sword", playerWeapons.SwordUnlocked, swordImage, swordButton, swordLocked, swordUnlocked);
        }
    }

    void SetWeaponState(string weapon, bool isUnlocked, Image weaponImage, Button weaponButton, GameObject lockedObj, GameObject unlockedObj) {
        // Update the image alpha and button interactability based on the unlock status
        if (isUnlocked) {
            SetAlpha(weaponImage, 1f);  // Fully visible for unlocked weapons
            weaponButton.interactable = true;  // Enable button for unlocked weapon

            // Deactivate locked and activate unlocked GameObject
            lockedObj.SetActive(false);
            unlockedObj.SetActive(true);
        } else {
            SetAlpha(weaponImage, 0.25f);  // Dimmed for locked weapons
            weaponButton.interactable = false;  // Disable button for locked weapon

            // Deactivate unlocked and activate locked GameObject
            lockedObj.SetActive(true);
            unlockedObj.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SelectWeapon(string weapon) {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.buttonClickSFX);

        PlayerTable playerTable = dbConnection.Table<PlayerTable>().FirstOrDefault(pw => pw.PlayerId == 1); // Assume PlayerId = 1 for now
        PlayerWeapons playerWeapons = dbConnection.Table<PlayerWeapons>().FirstOrDefault(pw => pw.PlayerId == 1); // Assume PlayerId = 1 for now


        GameObject weaponDesc = GetWeaponDescription(weapon);
        selectedWeapon = weapon;
        Debug.Log($"Selected Weapon: {selectedWeapon}");
        deactivateDesc();
        weaponDesc.SetActive(true);

        equipButtonText.text = "equip";

        SetAlpha(axeImage, 0.25f);
        SetAlpha(boomerangImage, 0.25f);
        SetAlpha(whipImage, 0.25f);
        SetAlpha(swordImage, 0.25f);

        if (playerWeapons.equippedWeapon == selectedWeapon) { // set to equipped if nakaequip na weap
            equipButtonText.text = "equipped";
     
        }

        // Set selected weapon alpha to 1f (selected state)
        switch (weapon) {
            case "Axe":
                SetAlpha(axeImage, 1f);
                break;
            case "Boomerang":
                SetAlpha(boomerangImage, 1f);
                break;
            case "Whip":
                SetAlpha(whipImage, 1f);
                break;
            case "Sword":
                SetAlpha(swordImage, 1f);
                break;
        }   
    }

    public void SelectLockedWeapon(string weapon) {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.buttonClickSFX);
        PlayerTable playerTable = dbConnection.Table<PlayerTable>().FirstOrDefault();
        PlayerWeapons playerWeapons = dbConnection.Table<PlayerWeapons>().FirstOrDefault(pw => pw.PlayerId == playerTable.PlayerId);

        GameObject weaponDesc = GetWeaponDescription(weapon);
        selectedWeapon = weapon;
        Debug.Log($"Selected locked weapon: {selectedWeapon}");
        deactivateDesc();
        weaponDesc.SetActive(true);

        equipButtonText.text = "unlock";

        SetAlpha(axeImage, 0.25f);
        SetAlpha(boomerangImage, 0.25f);
        SetAlpha(whipImage, 0.25f);
        SetAlpha(swordImage, 0.25f);

        // Set selected weapon alpha to 1f (selected state)
        if (playerTable.PlayerGem < 100) {
            equipButtonText.text = "not enough gems";
            Color color = equipButtonText.color;
            color.a = Mathf.Clamp01(1 - 0.8f);
            equipButtonText.color = color;

        }
        switch (weapon) {
            case "Axe":
                SetAlpha(axeImage, 1f);
                break;
            case "Boomerang":
                SetAlpha(boomerangImage, 1f);
                boomerangUnlockLabel.SetActive(true);
                boomerangGem.SetActive(true);
                boomerangGemIcon.SetActive(true);
                break;
            case "Whip":
                SetAlpha(whipImage, 1f);
                whipUnlockLabel.SetActive(true);
                whipGem.SetActive(true);
                whipGemIcon.SetActive(true);
                break;
            case "Sword":
                SetAlpha(swordImage, 1f);
                swordUnlockLabel.SetActive(true);
                swordGem.SetActive(true);
                swordGemIcon.SetActive(true);
                break;
        }
    }

    public void deactivateDesc() {
        axeDesc.SetActive(false);
        BoomerangDesc.SetActive(false);
        whipDesc.SetActive(false);
        swordDesc.SetActive(false);
    }

    private GameObject GetWeaponDescription(string weapon) {
        // Check if the equip button text is "Equip" before returning the weapon description

            // Disable the unlock labels if the weapon is equippable
            boomerangUnlockLabel.SetActive(false);
            boomerangGem.SetActive(false);
            boomerangGemIcon.SetActive(false);
            whipUnlockLabel.SetActive(false);
            whipGem.SetActive(false);
            whipGemIcon.SetActive(false);
            swordUnlockLabel.SetActive(false);
            swordGem.SetActive(false);
            swordGemIcon.SetActive(false);


        switch (weapon) {
            case "Axe":
                return axeDesc;
            case "Boomerang":
                return BoomerangDesc;
            case "Whip":
                return whipDesc;
            case "Sword":
                return swordDesc;
            default:
                return null;
        }
    }
    public string GetWeapon() {
        return selectedWeapon;
    }

    public void equipButtonClicked() {
        if (equipButtonText.text == "equip") { // WEAPON EQUIP
            AudioManager.Instance.PlaySFX(AudioManager.Instance.equipButtonSFX);
            PlayerTable playerTable = dbConnection.Table<PlayerTable>().FirstOrDefault();  
            PlayerWeapons playerWeapons = dbConnection.Table<PlayerWeapons>().FirstOrDefault(pw => pw.PlayerId == playerTable.PlayerId);

            playerWeapons.equippedWeapon = selectedWeapon;
            equipButtonText.text = "equipped";
            dbConnection.Update(playerWeapons);
            Debug.Log($"Weapon equipped: {selectedWeapon}");
        } else if (equipButtonText.text == "unlock") { // WEAPON UNLOCK
            AudioManager.Instance.PlaySFX(AudioManager.Instance.unlockupgradeButtonSFX);
            Debug.Log($"Weapon unlocked: {selectedWeapon}");
            UnlockWeapon(selectedWeapon);
            var existingPlayer = dbConnection.Table<PlayerTable>().FirstOrDefault();
            playerGemText.text = existingPlayer.PlayerGem.ToString();
            playerGoldText.text = existingPlayer.PlayerGold.ToString();
        }
    }

    void UnlockWeapon(string weapon) {
        PlayerTable playerTable = dbConnection.Table<PlayerTable>().FirstOrDefault(pw => pw.PlayerId == 1); // Assume PlayerId = 1 for now
        PlayerWeapons playerWeapons = dbConnection.Table<PlayerWeapons>().FirstOrDefault(pw => pw.PlayerId == 1); // Assume PlayerId = 1 for now

        int unlockCost = 100; // Set cost to unlock each weapon

        if (playerTable.PlayerGem >= unlockCost) {
            switch (weapon) {
                case "Boomerang":
                    if (!playerWeapons.BoomerangUnlocked) {
                        playerWeapons.BoomerangUnlocked = true;
                        playerTable.PlayerGem -= unlockCost;
                    }
                    break;
                case "Whip":
                    if (!playerWeapons.WhipUnlocked) {
                        playerWeapons.WhipUnlocked = true;
                        playerTable.PlayerGem -= unlockCost;
                    }
                    break;
                case "Sword":
                    if (!playerWeapons.SwordUnlocked) {
                        playerWeapons.SwordUnlocked = true;
                        playerTable.PlayerGem -= unlockCost;
                    }
                    break;
            }

            // Save the updated PlayerWeapons data back to the database
            dbConnection.Update(playerWeapons);
            dbConnection.Update(playerTable);

            Debug.Log($"{weapon} unlocked! Remaining Gems: {playerTable.PlayerGem}");

            // Update UI (re-enable button or change UI text)
            LoadWeaponStates();
            SelectWeapon(weapon);
            equipButtonText.text = "equip"; // Change to "Equip" after unlocking
        } else {
            equipButtonText.text = "not enough gold";
        }

        playerGemText.text = playerTable.PlayerGem.ToString();
        playerGoldText.text = playerTable.PlayerGold.ToString();
    }

    void SetAlpha(Image image, float alpha) {
        Color color = image.color;  // Get the current color
        color.a = alpha;  // Set the alpha value
        image.color = color;  // Apply the new color
    }

    void OnDestroy() {
        // Close the database connection when the object is destroyed
        if (dbConnection != null) {
            dbConnection.Close();
            dbConnection.Dispose();
        }
    }
}
