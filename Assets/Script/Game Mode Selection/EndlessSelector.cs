using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using SQLite4Unity3d;
using System.Linq;

public class EndlessSelector : MonoBehaviour {
    private string[] maps = { "Abyzath", "Nekrothar", "Evergale", "Utopia" };
    private string selectedMap;

    public Button abyzathButton, nekrotharButton, evergaleButton, utopiaButton;
    public CanvasGroup abyzathCanvasGroup, nekrotharCanvasGroup, evergaleCanvasGroup, utopiaCanvasGroup;
    public TMP_Text selectMapButtonText, mapDifficultyText, levelLabel;
    public Button playEndlessButton;
    public TMP_Text playEndlessButtonText;
    public GameObject nekrotharLocked, nekrotharUnlocked;
    public GameObject evergaleLocked, evergaleUnlocked;
    public GameObject utopiaLocked, utopiaUnlocked;

    private string databaseName = "PlayerDatabase.db";
    private SQLiteConnection dbConnection;

    // code similar to WeaponSelector

    // Start is called before the first frame update
    void Start() {
        string path = System.IO.Path.Combine(Application.persistentDataPath, databaseName);
        dbConnection = new SQLiteConnection(path, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.FullMutex);
        deselectMaps();
        GetMapProgress();

        playEndlessButton.interactable = false;
        playEndlessButtonText.color = new Color(playEndlessButtonText.color.r, playEndlessButtonText.color.g, playEndlessButtonText.color.b, 0.25f);
    }

    // Update is called once per frame
    void Update() {

    }

    public void deselectMaps() {
        SetCanvasGroupAlpha(abyzathCanvasGroup, 0.25f);
        SetCanvasGroupAlpha(nekrotharCanvasGroup, 0.25f);
        SetCanvasGroupAlpha(evergaleCanvasGroup, 0.25f);
        SetCanvasGroupAlpha(utopiaCanvasGroup, 0.25f);
        playEndlessButton.interactable = false;
        playEndlessButtonText.color = new Color(playEndlessButtonText.color.r, playEndlessButtonText.color.g, playEndlessButtonText.color.b, 0.25f);
        levelLabel.text = "";
        mapDifficultyText.text = "";
    }

    public void SelectMap(string map) {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.buttonClickSFX);
        CanvasGroup mapCanvasGroup = GetMapCanvasGroup(map);
        selectedMap = map;
        Debug.Log($"Selected Map: {selectedMap}");

        // Deselect all other maps
        DeselectAllMaps();

        // Set selected map's alpha to 1
        SetCanvasGroupAlpha(mapCanvasGroup, 1f);

        switch (map) {
            case "Abyzath":
                levelLabel.text = "Level 1";
                mapDifficultyText.text = "Easy";
                break;
            case "Nekrothar":
                levelLabel.text = "Level 2";
                mapDifficultyText.text = "Easy";
                break;
            case "Evergale":
                levelLabel.text = "Level 3";
                mapDifficultyText.text = "Medium";
                break;
            case "Utopia":
                levelLabel.text = "Level 4";
                mapDifficultyText.text = "Hard";
                break;
            default:
                mapDifficultyText.text = "Difficulty: Unknown";
                break;
        }

        playEndlessButton.interactable = true;
        playEndlessButtonText.color = new Color(playEndlessButtonText.color.r, playEndlessButtonText.color.g, playEndlessButtonText.color.b, 1f);
    }

    public void LoadSelectedMap()
    { // PALITAN TO SA ENDLESS MAP MAP 1 ENDLESS ETC
        AudioManager.Instance.PlaySFX(AudioManager.Instance.startButtonSFX);

        switch (selectedMap)
        {
            case "Abyzath":
                SceneManager.LoadScene("Map 1 Endless");
                break;
            case "Nekrothar":
                SceneManager.LoadScene("Map 2 Endless");
                break;
            case "Evergale":
                SceneManager.LoadScene("Map 3 Endless");
                break;
            case "Utopia":
                SceneManager.LoadScene("Map 4 Endless");
                break;
            default:
                mapDifficultyText.text = "Difficulty: Unknown";
                break;
        }
    }


    private CanvasGroup GetMapCanvasGroup(string map) {
        switch (map) {
            case "Abyzath":
                return abyzathCanvasGroup;
            case "Nekrothar":
                return nekrotharCanvasGroup;
            case "Evergale":
                return evergaleCanvasGroup;
            case "Utopia":
                return utopiaCanvasGroup;
            default:
                return null;
        }
    }

    public void GetMapProgress() {
        // query PlayerTable for Map2Unlocked, Map3Unlocked and Map4Unlocked values, if 0, stay locked, if 1, make map selectable

        PlayerTable playerTable = dbConnection.Table<PlayerTable>().FirstOrDefault();

        if (playerTable.Map2Unlocked == 1) { // map is unlocked, make it clickable and show image
            nekrotharButton.interactable = true;
            nekrotharLocked.SetActive(false);
            nekrotharUnlocked.SetActive(true);
        }

        if (playerTable.Map3Unlocked == 1) {
            evergaleButton.interactable = true;
            evergaleUnlocked.SetActive(true);
            evergaleLocked.SetActive(false);

        }

        if (playerTable.Map4Unlocked == 1) {
            utopiaButton.interactable = true;
            utopiaUnlocked.SetActive(true);
            utopiaLocked.SetActive(false);
        }
    }

    private void DeselectAllMaps() {
        SetCanvasGroupAlpha(abyzathCanvasGroup, 0.25f);
        SetCanvasGroupAlpha(nekrotharCanvasGroup, 0.25f);
        SetCanvasGroupAlpha(evergaleCanvasGroup, 0.25f);
        SetCanvasGroupAlpha(utopiaCanvasGroup, 0.25f);
        playEndlessButton.interactable = false;
        playEndlessButtonText.color = new Color(playEndlessButtonText.color.r, playEndlessButtonText.color.g, playEndlessButtonText.color.b, 0.25f);
    }

    private void SetCanvasGroupAlpha(CanvasGroup canvasGroup, float alpha) {
        if (canvasGroup == null)
            return;

        canvasGroup.alpha = alpha;
    }

    void OnDestroy() {
        // Close the database connection when the object is destroyed
        if (dbConnection != null) {
            dbConnection.Close();
            dbConnection.Dispose();
        }
    }
}
