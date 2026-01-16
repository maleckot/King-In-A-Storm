using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; // Make sure to include this for Image component

public class FadeOut : MonoBehaviour {
    public Image blackImage; // Reference to the BlackImage
    public float fadeDuration = 0.5f; // Duration of the fade-in effect

    private void Start() {
        // Start fading in the BlackImage when the scene starts
        StartCoroutine(FadeInBlack());
    }

    private IEnumerator FadeInBlack() {
        float timeElapsed = 0f;
        float startAlpha = 0f; // Start fully transparent
        float targetAlpha = 1f; // Target fully opaque (black)

        // Set the initial alpha to 0 so the BlackImage starts transparent
        blackImage.color = new Color(blackImage.color.r, blackImage.color.g, blackImage.color.b, startAlpha);

        // Fade in the BlackImage by gradually changing its alpha value
        while (timeElapsed < fadeDuration) {
            float progress = timeElapsed / fadeDuration;

            // Gradually change alpha to simulate the fade-in effect
            blackImage.color = new Color(blackImage.color.r, blackImage.color.g, blackImage.color.b, Mathf.Lerp(startAlpha, targetAlpha, progress));

            timeElapsed += Time.deltaTime;
            yield return null;
        }

        // Ensure the final value is set for the BlackImage alpha
        blackImage.color = new Color(blackImage.color.r, blackImage.color.g, blackImage.color.b, targetAlpha);

        SceneManager.LoadScene("Main Menu");
    }
}
