using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HeatMeter : MonoBehaviour
{
    [SerializeField] private Slider heatSlider; // Reference to the heat slider
    [SerializeField] private float maxHeat = 100f; // Maximum heat value
    [SerializeField] private float heatIncreaseRate = 0.5f; // Rate of heat increase per second
    private Button thisButton; // Reference to the button this script is attached to

    private float currentHeat = 0f;

    private void Start()
    {
        Debug.Log("HeatMeter script started");

        // Get the Button component attached to the same GameObject
        thisButton = GetComponent<Button>();

        if (thisButton != null)
        {
            thisButton.interactable = false; // Initially disable the button
            Debug.Log("Button component found and interactable set to false");
        }
        else
        {
            Debug.LogError("Button component is not found on this GameObject.");
        }

        if (heatSlider != null)
        {
            heatSlider.maxValue = maxHeat;
            heatSlider.value = currentHeat;
        }

        StartCoroutine(IncreaseHeatOverTime());
    }


    private IEnumerator IncreaseHeatOverTime()
    {
        while (true)
        {
            Debug.Log("Increasing heat...");
            if (currentHeat < maxHeat)
            {
                currentHeat += heatIncreaseRate;
                currentHeat = Mathf.Clamp(currentHeat, 0, maxHeat);
                UpdateHeatSlider();
            }

            yield return new WaitForSeconds(1f);
        }
    }

    private void UpdateHeatSlider()
    {
        if (heatSlider != null)
        {
            heatSlider.value = currentHeat; // Update the slider's value
        }

        // Debug log to check currentHeat and the button interactability state
        Debug.Log($"Current Heat: {currentHeat}, Max Heat: {maxHeat}");

        // Ensure the button is assigned
        if (thisButton != null)
        {
            if (currentHeat >= maxHeat)
            {
                thisButton.interactable = true; // Enable the button when heat is full
            }
            else
            {
                thisButton.interactable = false; // Disable the button when heat is not full
            }

            // Debug log to confirm button's interactable state
            Debug.Log($"Button Interactable: {thisButton.interactable}");
        }
        else
        {
            Debug.LogError("Button component is not assigned properly.");
        }
    }


    public bool IsHeatFull()
    {
        return currentHeat >= maxHeat; // Check if heat is maxed out
    }

    public void ResetHeat()
    {
        currentHeat = 0f;
        UpdateHeatSlider();
    }
}
