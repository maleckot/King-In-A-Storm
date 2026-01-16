using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuNavManager : MonoBehaviour {
    public GameObject confirmExit;
    private void Start() {
        AudioManager.Instance.StopBGM();;
        AudioManager.Instance.PlayBGM(AudioManager.Instance.mainMenuBGM);
    }

    // Method to load a scene by name
    public void LoadSceneByName() {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.buttonClickSFX);
        SceneManager.LoadScene("Game Mode Scene");

    }

    // Optional: Method to load a scene by index
    public void LoadSceneByIndex() {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.buttonClickSFX);
        SceneManager.LoadScene("Load Out Scene");

    }
     
    public void SelectExit() {
        if (confirmExit != null) {
            confirmExit.SetActive(true);
        }

        AudioManager.Instance.PlaySFX(AudioManager.Instance.exitButtonSFX);
    }

    public void ExitApplication() {
#if UNITY_EDITOR
        AudioManager.Instance.PlaySFX(AudioManager.Instance.buttonClickSFX);
        PlayerPrefs.DeleteAll(); // DELETE TO PAG TAPOS NA DEBUGGING
        // Stop play mode in the Unity Editor
        EditorApplication.isPlaying = false;
#else
        // Quit the application in a built version
        AudioManager.Instance.PlaySFX(AudioManager.Instance.buttonClickSFX);
        Application.Quit();
#endif
    }

    public void declineExit() {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.buttonClickSFX);
        confirmExit.SetActive(false);
    }
}
