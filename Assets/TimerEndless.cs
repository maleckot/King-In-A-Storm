using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SQLite4Unity3d;
using System.Linq;

public class TimerEndless : MonoBehaviour
{
    public float timeLimit = 10f;
    public TMP_Text timerText;
    public GameObject victoryPanel;
    public GameObject resultPanel;

    private float timer = 0f;
    //public GameObject bosspawn;
    private bool hasTimerEnded = false;
    private bool isPlayerDead = false;
    //private bool isBossSpawned = false;
    public HealthController healthController;
    public BossController bossHealthController;
    public Player player;
    private string databaseName = "PlayerDatabase.db";
    private SQLiteConnection dbConnection;
    private CampaignSelector campaignSelector;
    public FinalBossController finalBoss;
    private int gemsCollected = 0;
    private int coinsCollected = 0;
    public TMP_Text survivedtime;
    void Start()
    {
        string path = System.IO.Path.Combine(Application.persistentDataPath, databaseName);
        dbConnection = new SQLiteConnection(path, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.FullMutex);
        timer = 0;
        victoryPanel.SetActive(false);
        resultPanel.SetActive(false);
        //bosspawn.SetActive(false);

        if (healthController == null)
        {
            healthController = FindObjectOfType<HealthController>();
        }

        if (campaignSelector == null)
        {
            campaignSelector = FindObjectOfType<CampaignSelector>();
        }

        //if (bossHealthController == null) { bossHealthController = bosspawn.GetComponent<BossController>(); }
    }

    void Update()
    {
        // Check if the player is dead and handle game over
        if (healthController != null && healthController._currentHealth <= 0)
        {
            if (!isPlayerDead)
            {
                isPlayerDead = true;
                Debug.Log("dead na player");// Set player death status to true
                EndTimer(); // End the game
            }
            return; // Skip further updates when the player is dead
        }
        // Update timer UI for display purposes only
        timer += Time.deltaTime;
        survivedtime.text = ((int)timer).ToString();

        UpdateTimerUI();
    }

    void UpdateTimerUI()
    {
        int minutes = Mathf.FloorToInt(timer / 60);
        int seconds = Mathf.FloorToInt(timer % 60);
        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    void EndTimer()
    {
        hasTimerEnded = true;
        UpdateTimerUI();// Set the timer status
        /*StartCoroutine(DelayedShowVictoryAndResultSequence());
        Debug.Log("Nagcall end timer");*/
    }

    IEnumerator DelayedShowVictoryAndResultSequence()
    {
        yield return new WaitForSeconds(2f);  // Add a 2-second delay
        StartCoroutine(ShowVictoryAndResultSequence());
    }


    IEnumerator ShowVictoryAndResultSequence()
    {

        victoryPanel.SetActive(true);
        Time.timeScale = 0f;

        // Wait for the button click to hide the victory panel
        yield return new WaitUntil(() => victoryButtonClicked);
        AudioManager.Instance.PlayBGM(AudioManager.Instance.victoryPanelBGM);
        victoryPanel.SetActive(false); // Hide the victory panel
        resultPanel.SetActive(true);   // Show the result panel

    }

    // Flag to track if the victory button was clicked
    private bool victoryButtonClicked = false;

    // This method will be called when the victory button is clicked
    public void OnVictoryButtonClick()
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.buttonClickSFX);
        victoryButtonClicked = true; // Set the flag to true
    }

    // This method will be called when the result button is clicked
    public void OnResultButtonClick()
    {
        // set gold, gem, and unlock next level here (unlock Map2)
        AudioManager.Instance.PlaySFX(AudioManager.Instance.buttonClickSFX);
        // this unlocks next map
        string selectedMap = CampaignSelector.SelectedMap;

        if (string.IsNullOrEmpty(selectedMap))
        {
            Debug.LogWarning("Selected map is null or empty.");
            return;
        }

        PlayerTable playerTable = dbConnection.Table<PlayerTable>().FirstOrDefault();

    
        gemsCollected = player.GetGemsCollected();
        coinsCollected = player.GetCoinsCollected();
        playerTable.PlayerGem += gemsCollected;
        playerTable.PlayerGold += coinsCollected;

        dbConnection.Update(playerTable);

        SceneManager.LoadScene("Main Menu");
        resultPanel.SetActive(false); // Hide the result panel
    }

    public float GetElapsedTime()
    {
        return timer;
    }

    void OnDestroy()
    {
        // Close the database connection when the object is destroyed
        if (dbConnection != null)
        {
            dbConnection.Close();
            dbConnection.Dispose();
        }
    }
}
