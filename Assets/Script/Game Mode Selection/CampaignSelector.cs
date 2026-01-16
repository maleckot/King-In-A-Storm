using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using SQLite4Unity3d;
using System.Linq;

public class CampaignSelector : MonoBehaviour
{
    private string[] maps = {"Abyzath", "Nekrothar", "Evergale", "Utopia"};
    public static string SelectedMap {
        get; private set;
    }
    public Button abyzathButton, nekrotharButton, evergaleButton, utopiaButton;
    public CanvasGroup abyzathCanvasGroup, nekrotharCanvasGroup, evergaleCanvasGroup, utopiaCanvasGroup;
    public TMP_Text selectMapButtonText, timeLimitText, mapDifficultyText, levelLabel;
    public Button playCampaignButton;
    public TMP_Text playCampaignButtonText;
    public GameObject nekrotharLocked, nekrotharUnlocked;
    public GameObject evergaleLocked, evergaleUnlocked;
    public GameObject utopiaLocked, utopiaUnlocked;

    private string databaseName = "PlayerDatabase.db";
    private SQLiteConnection dbConnection;

    // code similar to WeaponSelector

    // Start is called before the first frame update
    void Start()
    {
        DontDestroyOnLoad(gameObject);

        string path = System.IO.Path.Combine(Application.persistentDataPath, databaseName);
        dbConnection = new SQLiteConnection(path, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.FullMutex);
        deselectMaps();
        GetMapProgress();

        playCampaignButton.interactable = false;
        playCampaignButtonText.color = new Color(playCampaignButtonText.color.r, playCampaignButtonText.color.g, playCampaignButtonText.color.b, 0.25f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void deselectMaps() {
        SetCanvasGroupAlpha(abyzathCanvasGroup, 0.25f);
        SetCanvasGroupAlpha(nekrotharCanvasGroup, 0.25f);
        SetCanvasGroupAlpha(evergaleCanvasGroup, 0.25f);
        SetCanvasGroupAlpha(utopiaCanvasGroup, 0.25f);
        playCampaignButton.interactable = false;
        playCampaignButtonText.color = new Color(playCampaignButtonText.color.r, playCampaignButtonText.color.g, playCampaignButtonText.color.b, 0.25f);
        levelLabel.text = "";
        timeLimitText.text = "";
        mapDifficultyText.text = "";
    }

    public void SelectMap(string map) {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.buttonClickSFX);
        CanvasGroup mapCanvasGroup = GetMapCanvasGroup(map);
        SelectedMap = map;

        Debug.Log($"Selected Map: {SelectedMap}");

        // Deselect all other maps
        DeselectAllMaps();

        // Set selected map's alpha to 1
        SetCanvasGroupAlpha(mapCanvasGroup, 1f);

        switch (map) {
            case "Abyzath":
                levelLabel.text = "Level 1";
                timeLimitText.text = "10 min";
                mapDifficultyText.text = "Easy";
                break;
            case "Nekrothar":
                levelLabel.text = "Level 2";
                timeLimitText.text = "10 min";
                mapDifficultyText.text = "Easy";
                break;
            case "Evergale":
                levelLabel.text = "Level 3";
                timeLimitText.text = "15 min";
                mapDifficultyText.text = "Medium";
                break;
            case "Utopia":
                levelLabel.text = "Level 4";
                timeLimitText.text = "20 min";
                mapDifficultyText.text = "Hard";
                break;
            default:
                timeLimitText.text = "Time Limit: Unknown";
                mapDifficultyText.text = "Difficulty: Unknown";
                break;
        }

        playCampaignButton.interactable = true;
        playCampaignButtonText.color = new Color(playCampaignButtonText.color.r, playCampaignButtonText.color.g, playCampaignButtonText.color.b, 1f);
    }

    public void LoadSelectedMap() {
        // start button sfx here
        AudioManager.Instance.PlaySFX(AudioManager.Instance.startButtonSFX);

        switch (SelectedMap) {
            case "Abyzath":
                SceneManager.LoadScene("Map 1");
                break;
            case "Nekrothar":
                SceneManager.LoadScene("Map 2");
                break;
            case "Evergale":
                SceneManager.LoadScene("Map 3");
                break;
            case "Utopia":
                SceneManager.LoadScene("Map 4");
                break;
            default:
                timeLimitText.text = "Time Limit: Unknown";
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
            nekrotharLocked.SetActive(false);
            nekrotharUnlocked.SetActive(true);
            nekrotharButton.interactable = true;
        }

        if (playerTable.Map3Unlocked == 1) {
            evergaleLocked.SetActive(false);
            evergaleUnlocked.SetActive(true);
            evergaleButton.interactable = true;

        }

        if (playerTable.Map4Unlocked == 1) {
            utopiaLocked.SetActive(false);
            utopiaUnlocked.SetActive(true);
            utopiaButton.interactable = true;
        }
    }

    private void DeselectAllMaps() {
        SetCanvasGroupAlpha(abyzathCanvasGroup, 0.25f);
        SetCanvasGroupAlpha(nekrotharCanvasGroup, 0.25f);
        SetCanvasGroupAlpha(evergaleCanvasGroup, 0.25f);
        SetCanvasGroupAlpha(utopiaCanvasGroup, 0.25f);
        playCampaignButton.interactable = false;
        playCampaignButtonText.color = new Color(playCampaignButtonText.color.r, playCampaignButtonText.color.g, playCampaignButtonText.color.b, 0.25f);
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
