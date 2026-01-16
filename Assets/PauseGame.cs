using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseGame : MonoBehaviour
{
    private bool isPaused = false;
    public GameObject confirmationPanel;

    public GameObject PauseBG;
    public GameObject uiPanel;
    public GameObject ResumeBtn;

    public void TogglePause()
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.buttonClickSFX);
        isPaused = !isPaused;

        if (isPaused)
        {
            Time.timeScale = 0f; 
            PauseBG.SetActive(true);

           
        }
        else
        {
            Time.timeScale = 1f;
            PauseBG.SetActive(false);
            
        }

        
    }
    public void ToggleResume()
    {
        if (isPaused)
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.buttonClickSFX);
            isPaused = false;
            Time.timeScale = 1f;
            PauseBG.SetActive(false);
            confirmationPanel.SetActive(false);
        }
    }
    public void ShowQuitConfirmation()
    {
        // Pause the game (if it's running) and show the confirmation panel
        Time.timeScale = 0f;  // Stop the game time (pause the game)
        isPaused = true;  // Update the game state
        confirmationPanel.SetActive(true);  // Show the confirmation panel
    }

    /*public void ResumeGame()
    {
        // Resume the game and hide the confirmation panel
        Time.timeScale = 1f;  // Resume game time
        isGamePaused = false;
        confirmationPanel.SetActive(false);  // Hide the confirmation panel
    }*/

    public void QuitGame()
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.buttonClickSFX);
        // Load the main menu scene (you can specify the actual scene name or build index)
        SceneManager.LoadScene("Main Menu");  // Replace "MainMenu" with your main menu scene name
        Time.timeScale = 1f;

    }

}
