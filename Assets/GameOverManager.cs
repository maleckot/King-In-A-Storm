using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SQLite4Unity3d;
using System.Linq;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public GameObject gameOverPanel;  // Panel displayed for game over
    public GameObject resultPanel;   // Panel displayed for results
    private string databaseName = "PlayerDatabase.db";
    private SQLiteConnection dbConnection;
    private Player player;
    private bool gameOverButtonClicked = false;  // Flag to track button click

    void Start()
    {
        // Ensure panels are initially hidden
        string path = System.IO.Path.Combine(Application.persistentDataPath, databaseName);
        dbConnection = new SQLiteConnection(path, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.FullMutex);
        gameOverPanel.SetActive(false);
        resultPanel.SetActive(false);
        player = FindObjectOfType<Player>();
    }

    public void TriggerGameOver()
    {
        StartCoroutine(ShowGameOverSequence());
    }

    private IEnumerator ShowGameOverSequence()
    {
        float deathAnimationDuration = 2f;

        // Wait for the death animation to complete
        yield return new WaitForSeconds(deathAnimationDuration);
        AudioManager.Instance.PlayBGM(AudioManager.Instance.gameoverPanelBGM);
        // Show the Game Over panel
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f; // Freeze the game

        // Wait until the Game Over button is clicked
        yield return new WaitUntil(() => gameOverButtonClicked);

        // Hide the Game Over panel and show the Result panel
        gameOverPanel.SetActive(false);
        resultPanel.SetActive(true);
    }

    // Method to be called when the Game Over button is clicked
    public void OnGameOverButtonClick()
    {
        gameOverButtonClicked = true;  // Set the flag to true
        AudioManager.Instance.PlaySFX(AudioManager.Instance.buttonClickSFX);
    }

    // Method to close the Result panel
    public void OnResultButtonClick()
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.buttonClickSFX);
        resultPanel.SetActive(false); // Hide the Result panel
        SceneManager.LoadScene("Main Menu");
        Debug.Log($"nacclick mo siya tang ina mo");
        Time.timeScale = 1f;          // Unfreeze the game if needed

        // set collected gold and gems to table
        /*PlayerTable playerTable = dbConnection.Table<PlayerTable>().FirstOrDefault();
        int gemsCollected = player.GetGemsCollected();
        int coinsCollected = player.GetCoinsCollected();
        playerTable.PlayerGem += gemsCollected;
        playerTable.PlayerGold += coinsCollected;
        dbConnection.Update(playerTable); */


    }
}
