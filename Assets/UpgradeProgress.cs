using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeProgress : MonoBehaviour
{
    // Use Image components directly corresponding to each stat
    public List<Image> armorProgressImages;
    public List<Image> hasteProgressImages;
    public List<Image> strengthProgressImages;
    public List<Image> healthProgressImages;
    public List<Image> regenProgressImages;
    public List<Image> magnetProgressImages;

    public Sprite upgraded;
    public Sprite notUpgraded;
        public static UpgradeManager Instance { get; private set; }

    public void UpdateStatProgress(string statName, int level)
    {
        switch (statName)
        {
            case "Armor":
                UpdateProgressIndicators(armorProgressImages, level);
                break;
            case "Haste":
                UpdateProgressIndicators(hasteProgressImages, level);
                break;
            case "Strength":
                UpdateProgressIndicators(strengthProgressImages, level);
                break;
            case "Health":
                UpdateProgressIndicators(healthProgressImages, level);
                break;
            case "Regeneration":
                UpdateProgressIndicators(regenProgressImages, level);
                break;
            case "Magnet":
                UpdateProgressIndicators(magnetProgressImages, level);
                break;
            default:
                Debug.LogWarning($"No progress indicator found for stat: {statName}");
                break;
        }
    }

    private void UpdateProgressIndicators(List<Image> progressImages, int level)
    {
        for (int i = 0; i < progressImages.Count; i++)
        {
            if (progressImages[i] != null)
            {
                progressImages[i].sprite = (i < level) ? upgraded : notUpgraded;
            }
            else
            {
                Debug.LogError($"No Image component found at index {i}.");
            }
        }
    }
}