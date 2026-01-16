using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SQLite4Unity3d;
using System.Linq;

public class Timer : MonoBehaviour
{
    public float timeLimit = 10f; 
    public TMP_Text timerText;         
    public GameObject victoryPanel;
    public GameObject resultPanel;
    
    private float timer = 0f;
    public GameObject bosspawn;
    private bool hasTimerEnded = false;
    private bool isPlayerDead = false;
    private bool isBossSpawned = false;
    public HealthController healthController;
    public BossController bossHealthController;
    public Player player;
    private string databaseName = "PlayerDatabase.db";
    private SQLiteConnection dbConnection;
    private CampaignSelector campaignSelector;
    public FinalBossController finalBoss;
    private int conditionforboss = 0;
    public int bossspawntime;
    private int gemsCollected = 0;
    private int coinsCollected = 0;
    void Start()
    {
        string path = System.IO.Path.Combine(Application.persistentDataPath, databaseName);
        dbConnection = new SQLiteConnection(path, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.FullMutex);
        timer = 0;
        victoryPanel.SetActive(false);
        resultPanel.SetActive(false);
        bosspawn.SetActive(false);

        if (healthController == null)
        {
            healthController = FindObjectOfType<HealthController>();
        }
        
        if (campaignSelector == null) { 
            campaignSelector = FindObjectOfType<CampaignSelector>();
        }

        if (bossHealthController == null) { bossHealthController = bosspawn.GetComponent<BossController>(); }

    }

    void Update()
    {
        // Check if the player is dead and pause the timer if so
        if (healthController != null && healthController._currentHealth <= 0)
        {
            if (!isPlayerDead)
            {
                isPlayerDead = true;  // Set player death status to true
            }
            return;  // Skip timer update when the player is dead
        }

        if (isBossSpawned &&
            ((bossHealthController != null && bossHealthController._currentHealth <= 0) ||
             (finalBoss != null && bossHealthController._currentHealth <= 0)))
        {
            EndTimer();
            Debug.Log("Deads na boss");
            return;
        }

        // may timer 
        /*if (!hasTimerEnded && !isPlayerDead)
        {
            if (timer < timeLimit)
            {
                timer += Time.deltaTime;  // Increment the timer
                UpdateTimerUI();  // Update the timer UI
            }
            else
            {
                EndTimer();  // End the timer when the limit is reached
            }
        }*/

        if (!isPlayerDead)
        {
       
            timer += Time.deltaTime;  // Increment the timer

            UpdateTimerUI();  // Update the timer UI
           
        }
    }


    void UpdateTimerUI()
    {
        // Stop updating the timer if it exceeds 600 seconds


        if (timer > timeLimit)
        {
            int minutes = Mathf.FloorToInt(timer / 60);
            int seconds = Mathf.FloorToInt(timer % 60);
            timerText.text = $"{minutes:00}:{seconds:00}";
        }

        conditionforboss = Mathf.FloorToInt(timer);
   

        if (conditionforboss == bossspawntime)
        {
            bosspawn.SetActive(true);
            isBossSpawned = true;
            Debug.Log("nag raran kaba tapos ito bossspawned: " + isBossSpawned);
        }
       
    }


    void EndTimer()
    {
        hasTimerEnded = true;
        StartCoroutine(DelayedShowVictoryAndResultSequence());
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

        if (string.IsNullOrEmpty(selectedMap)) {
            Debug.LogWarning("Selected map is null or empty.");
            return;
        }

        PlayerTable playerTable = dbConnection.Table<PlayerTable>().FirstOrDefault();

        switch(selectedMap) {
            case "Abyzath":
                playerTable.Map2Unlocked = 1;
                Debug.Log("Map 2 unlocked");
                break;

            case "Nekrothar":
                playerTable.Map3Unlocked = 1;
                Debug.Log("Map 3 unlocked");
                break;

            case "Evergale":
                playerTable.Map4Unlocked = 1;

                break;

            case "Utopia":
                Debug.Log("COMPLETE MO NA CAMPAIGN");

                break;
        }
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

        if (timer >= timeLimit)
        {
            return timer;
        }
        else {
            return timeLimit;
        }
    }

    void OnDestroy() {
        // Close the database connection when the object is destroyed
        if (dbConnection != null) {
            dbConnection.Close();
            dbConnection.Dispose();
        }
    }
}
