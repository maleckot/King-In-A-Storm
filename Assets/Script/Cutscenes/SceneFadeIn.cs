using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SceneFadeIn : MonoBehaviour {
    public Image blackImage; // Reference to the BlackImage (for fade-in effect)
    public CanvasGroup uiCanvasGroup; // CanvasGroup for the UI elements (buttons, text, etc.)
    public float fadeDuration = 1f; // Duration of the fade-in

    private void Start() {
        // Ensure the BlackImage is fully opaque at the start (black screen)
        blackImage.color = new Color(blackImage.color.r, blackImage.color.g, blackImage.color.b, 1f);

        // Start the fade-in process
        StartCoroutine(FadeIn());
    }

    private IEnumerator FadeIn() {
        // Fade out the BlackImage to reveal the UI
        float elapsedTime = 0f;
        float startBlackAlpha = blackImage.color.a; // Starting alpha of BlackImage (1)
        float targetBlackAlpha = 0f; // Target alpha (0, fully transparent)

        while (elapsedTime < fadeDuration) {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Lerp(startBlackAlpha, targetBlackAlpha, elapsedTime / fadeDuration);
            blackImage.color = new Color(blackImage.color.r, blackImage.color.g, blackImage.color.b, alpha);
            yield return null;
        }
        // Ensure the BlackImage is fully transparent at the end
        blackImage.color = new Color(blackImage.color.r, blackImage.color.g, blackImage.color.b, targetBlackAlpha);
    }
}
