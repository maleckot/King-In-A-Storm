using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class QuitManager : MonoBehaviour
{
    public GameObject confirmationPanel;
    private bool isGamePaused = false;

    void Start()
    {
        // Ensure the confirmation panel is hidden initially
        confirmationPanel.SetActive(false);
    }

    private void Update()
    {
       /* if (isGamePaused)
        {
            ResumeGame();
        }
        else
        {
            ShowQuitConfirmation();
        }*/
    }

    public void ShowQuitConfirmation()
    {
        // Pause the game (if it's running) and show the confirmation panel
        Time.timeScale = 0f;  // Stop the game time (pause the game)
        isGamePaused = true;  // Update the game state
        confirmationPanel.SetActive(true);  // Show the confirmation panel
    }

    public void ResumeGame()
    {
        // Resume the game and hide the confirmation panel
        Time.timeScale = 1f;  // Resume game time
        isGamePaused = false;
        confirmationPanel.SetActive(false);  // Hide the confirmation panel
    }

    public void QuitGame()
    {
        // Load the main menu scene (you can specify the actual scene name or build index)
        SceneManager.LoadScene("Main Menu");  // Replace "MainMenu" with your main menu scene name
        Time.timeScale = 1f;
    }
}
