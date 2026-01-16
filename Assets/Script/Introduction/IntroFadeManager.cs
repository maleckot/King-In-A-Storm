using UnityEngine;
using UnityEngine.SceneManagement; 
using TMPro; 
using UnityEngine.UI;
using System.Collections;
using SQLite4Unity3d;
using UnityEditor;

public class IntroFadeManager : MonoBehaviour {
    public Image fadeImage;  // Drag the black Image here in the inspector
    public GameObject photosensWarning, theExtensionLogo, sceneTwoLogo, tapAnywherePanel, welcomePanel;
    public float fadeDuration;  // Duration of the fade
    public float fadeDelay; // Delay before fade
    public TMP_InputField nameInputField;
    public Button okButton, photosensWarningButton, tapAnywhereButton; // Drag the OK button here

    public AudioClip photosensWarningSFX; // Drag the Photosens Warning SFX here
    public AudioClip tapAnywhereSFX;      // Drag the Tap Anywhere SFX here
    public AudioSource audioSource;      // Reference to the AudioSource

    private string databaseName = "PlayerDatabase.db";
    private SQLiteConnection dbConnection;
    private string playerName; // Variable to store user input
    private const string FirstTimeKey = "IsFirstTimeOpen";

    private void Start() {
        if (PlayerPrefs.GetInt(FirstTimeKey, 1) == 1) {

            PlayerPrefs.SetInt(FirstTimeKey, 0);
            PlayerPrefs.Save(); // turn this off to regen db?

            // Start with a fully transparent image
            okButton.interactable = false;
            FadeIn();

            string path = System.IO.Path.Combine(Application.persistentDataPath, databaseName);
            dbConnection = new SQLiteConnection(path, SQLiteOpenFlags.Create | SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.FullMutex);
            // Create a Player table (only if it doesn't already exist)
            dbConnection.CreateTable<PlayerTable>();
            dbConnection.CreateTable<PlayerStats>();
            dbConnection.CreateTable<PlayerWeapons>();
            Debug.Log("Database and tables created!");
        } else {
            LoadMainScene();
        }
    }

    private void PlaySFX(AudioClip clip) {
        if (audioSource != null && clip != null) {
            audioSource.PlayOneShot(clip);
        }
    }

    private void LoadMainScene() {
        // Load your main menu or the first game scene (adjust to your game’s needs)
        SceneManager.LoadScene("Main Menu");
    }

    // Call this method to start the fade in
    public void FadeIn() {
        StartCoroutine(Fade(1f, 0f));
    }

    // Call this method to start the fade out
    public void FadeOut() {
        StartCoroutine(Fade(0f, 1f));
    }

    // Coroutine to handle the fade effect
    private IEnumerator Fade(float startAlpha, float endAlpha) {
        float timeElapsed = 0f;

        // Save the initial alpha value of the image
        Color startColor = fadeImage.color;
        Color endColor = new Color(fadeImage.color.r, fadeImage.color.g, fadeImage.color.b, endAlpha);

        // Gradually change the alpha value over time
        while (timeElapsed < fadeDuration) {
            fadeImage.color = Color.Lerp(startColor, endColor, timeElapsed / fadeDuration);
            timeElapsed += Time.deltaTime;
            yield return null;
        }

        // Ensure the final alpha is exactly what we want
        fadeImage.color = endColor;
    }

    public void OnPhotosensWarningClicked() {
        PlaySFX(photosensWarningSFX);
        photosensWarningButton.interactable = false;
        StartCoroutine(FadeAndSwitchUI());
    }

    private IEnumerator FadeAndSwitchUI() {
        // Fade out the current panel (photosensWarning)
        FadeOut();
        yield return new WaitForSeconds(fadeDuration);
        photosensWarning.SetActive(false);
        theExtensionLogo.SetActive(true);
        FadeIn();
        yield return new WaitForSeconds(fadeDuration);

        FadeOut();
        yield return new WaitForSeconds(fadeDuration);
        theExtensionLogo.SetActive(false);
        sceneTwoLogo.SetActive(true);
        FadeIn();
        yield return new WaitForSeconds(fadeDuration);

        FadeOut();
        yield return new WaitForSeconds(fadeDuration);
        sceneTwoLogo.SetActive(false);
        tapAnywherePanel.SetActive(true);
        FadeIn();
        yield return new WaitForSeconds(fadeDuration);
    }

    public void OnTapAnywhere() {
        PlaySFX(tapAnywhereSFX);
        tapAnywhereButton.interactable = false;
        StartCoroutine(FadeOutAndProceed());
    }

    private IEnumerator FadeOutAndProceed() {
        FadeOut();
        yield return new WaitForSeconds(fadeDuration);
        tapAnywherePanel.SetActive(false);
        welcomePanel.SetActive(true);
        FadeIn();
        yield return new WaitForSeconds(fadeDuration);
    }

    public void OnOkButtonClicked() {
        // Get the value from the TextMeshPro InputField and store it in the variable
        PlaySFX(photosensWarningSFX);
        playerName = nameInputField.text;
        okButton.interactable = false;

        if (!string.IsNullOrEmpty(playerName)) {
            // Insert the player into the database
            PlayerTable newPlayer = new PlayerTable { PlayerName = playerName };
            dbConnection.Insert(newPlayer);

            Debug.Log($"Player '{playerName}' added to the database!");

            // Optionally log the confirmation
            Debug.Log("Player name: " + playerName);
        }

        // Proceed to the Main Menu scene
        StartCoroutine(FadeOutAndLoadMainMenu());
    }

    private IEnumerator FadeOutAndLoadMainMenu() {
        // Fade out before transitioning to the Main Menu scene
        FadeOut();
        yield return new WaitForSeconds(fadeDuration);
        SceneManager.LoadScene("Cut Scene");
    }

    public void OnInputValueChanged() {
        // Enable or disable the button based on whether the InputField is empty
        if (nameInputField.text  == "") {
            Debug.Log("Field is empty.");
            okButton.interactable = false;
        } else {
            okButton.interactable = true;
        }
    }
}
