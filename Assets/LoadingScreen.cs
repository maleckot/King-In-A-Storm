using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Data.Common;

public class LoadingScreen : MonoBehaviour
{
    public Slider loadingSlider; // Reference to the Slider in the UI.
    public TextMeshProUGUI progressText; // Reference to the TextMeshPro component for loading animation.
    public TextMeshProUGUI percentageText; // Reference to the TextMeshPro component for percentage.
    public GameObject loadingPanel; // Reference to the loading screen panel.
    private CampaignSelector campaignSelector;

    public float minIncrement = 4f; // Minimum random increment.
    public float maxIncrement = 8f; // Maximum random increment.
    public float interval = 0.5f; // Time interval between increments.
    public float delayBeforeStart = 2f; // Delay before filling starts.
    public float delayAfterComplete = 1f; // Delay after reaching 100% before hiding the panel.

    private bool canFill = false; // Flag to control when the slider can start filling.
    private float nextUpdateTime = 0f; // Time for the next update.

    
    void Start()
    {
        if (campaignSelector == null)
        {
            campaignSelector = FindObjectOfType<CampaignSelector>();
        }
        // Pause the game time.
        Time.timeScale = 0;
        if (loadingSlider != null)
        {
            loadingSlider.maxValue = 100f; // Set maximum value to 100.
            loadingSlider.value = 0f; // Start at 0.
        }

        if (progressText != null)
        {
            progressText.text = "Loading"; // Initialize loading text.
        }

        if (percentageText != null)
        {
            percentageText.text = "0%"; // Initialize percentage text.
        }

        // Start the animation coroutine for the dots.
        StartCoroutine(AnimateLoadingText());

        // Start the delay coroutine.
        StartCoroutine(StartFillingAfterDelay());
    }

    void Update()
    {

        if (canFill && loadingSlider.value < 100f && Time.unscaledTime >= nextUpdateTime)
        {
            // Add a random increment to the slider value.
            float randomIncrement = Random.Range(minIncrement, maxIncrement);
            loadingSlider.value = Mathf.Min(loadingSlider.value + randomIncrement, 100f);

            // Update the percentage text.
            if (percentageText != null)
            {
                percentageText.text = Mathf.RoundToInt(loadingSlider.value) + "%";
            }

            // Check if loading is complete.
            if (loadingSlider.value >= 100f)
            {
                StartCoroutine(OnLoadingComplete());
                string selectedMap = CampaignSelector.SelectedMap;
                AudioManager.Instance.StopBGM();

                if (string.IsNullOrEmpty(selectedMap))
                {
                    Debug.LogWarning("Selected map is null or empty.");
                    return;
                }
                switch (selectedMap)
                {
                    case "Abyzath":
                    case "AbyzathEndless":
                        AudioManager.Instance.PlayBGM(AudioManager.Instance.abyzathBGM);
                        break;

                    case "Nekrothar":
                    case "NekrotharEndless":

                        AudioManager.Instance.PlayBGM(AudioManager.Instance.nekrotharBGM);
                        break;

                    case "Evergale":
                    case "EvergaleEndless":

                        AudioManager.Instance.PlayBGM(AudioManager.Instance.evergaleBGM);
                        break;

                    case "Utopia":
                    case "UtopiaEndless":

                        AudioManager.Instance.PlayBGM(AudioManager.Instance.utopiaBGM);
                        break;

                    default:
                        Debug.LogWarning("Selected map does not have a corresponding BGM!");
                        break;
                }


                // Schedule the next update using unscaled time.
                nextUpdateTime = Time.unscaledTime + interval;
            }
        }
    }

    // Coroutine to animate the loading dots.
    private IEnumerator AnimateLoadingText()
    {
        while (true)
        {
            for (int i = 0; i < 3; i++)
            {
                if (progressText != null)
                {
                    progressText.text = "Loading" + new string('.', i);
                }
                yield return new WaitForSecondsRealtime(0.5f); // Use unscaled time for animation.
            }
        }
    }

    // Coroutine to handle the delay before starting the slider fill.
    private IEnumerator StartFillingAfterDelay()
    {
        yield return new WaitForSecondsRealtime(delayBeforeStart); // Use unscaled time for delay.
        canFill = true; // Allow the slider to start filling.
    }

    // Coroutine to handle actions after loading is complete.
    private IEnumerator OnLoadingComplete()
    {
        canFill = false; // Stop further updates to the slider.
        yield return new WaitForSecondsRealtime(delayAfterComplete); // Wait for a moment before hiding the panel.

        if (loadingPanel != null)
        {
            loadingPanel.SetActive(false); // Hide the loading screen.
        }

        // Resume the game time.
        Time.timeScale = 1;
    }
}
