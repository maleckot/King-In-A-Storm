using SQLite4Unity3d;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NavManager : MonoBehaviour {

    public GameObject campaignPanel;
    public GameObject endlessPanel;
    public GameObject selectGameMode;
    private string databaseName = "PlayerDatabase.db";
    private SQLiteConnection dbConnection;
    public EndlessSelector endlessSelector;
    public CampaignSelector campaignSelector;

    // Start is called before the first frame update
    void Start()
    {
        AudioManager.Instance.StopBGM();
        AudioManager.Instance.PlayBGM(AudioManager.Instance.gamemodeSelectBGM);
        string path = System.IO.Path.Combine(Application.persistentDataPath, databaseName);
        dbConnection = new SQLiteConnection(path, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.FullMutex);
        var existingPlayer = dbConnection.Table<PlayerTable>().FirstOrDefault(); // Gets player table (has playerid and name)
      
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void selectBackMainMenu() {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.buttonClickSFX);
        SceneManager.LoadScene("Main Menu");
    }

    public void selectCampaign() {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.buttonClickSFX);
        campaignPanel.SetActive(true);
    }

    public void selectEndless() {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.buttonClickSFX);
        endlessPanel.SetActive(true);
    }

    public void selectBackModeMenu() {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.buttonClickSFX);
        campaignPanel.SetActive(false);
        endlessPanel.SetActive(false);
        selectGameMode.SetActive(true);
        endlessSelector.deselectMaps();
        campaignSelector.deselectMaps();
    }
}
