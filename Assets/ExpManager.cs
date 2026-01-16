using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ExpManager : MonoBehaviour
{
    [SerializeField] private Slider expSlider;
    private int currentXP = 0;
    private int maxXP = 1000;
    [SerializeField] public GameObject levelUpPanel;
    public AbilityManager abilityManager;

    private int playerLevel = 1;
    private const int levelCap = 40;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI levelText1;

    private void Start()
    {
        expSlider.minValue = 0;
        expSlider.maxValue = 1;
        expSlider.value = 0;


        if (levelUpPanel != null)
            levelUpPanel.SetActive(false);

        UpdateLevelText();
    }


    public void AddXP(int amount)
    {
        // Check if player has reached the level cap
        if (playerLevel >= levelCap)
        {
            Debug.Log("Level cap reached. No more XP can be gained.");
            return;
        }

        currentXP += amount;

        if (currentXP >= maxXP)
        {
            LevelUp(); // Trigger level up
            AudioManager.Instance.PlaySFX(AudioManager.Instance.lvlUpSFX);
        }

        UpdateExpSlider();

        Debug.Log("XP Gained: " + amount + ". Current XP: " + currentXP + ". Max XP: " + maxXP);
    }

    private void UpdateExpSlider()
    {
        expSlider.value = (float)currentXP / maxXP;
    }

    private void LevelUp()
    {

        currentXP = 0;
        maxXP += 1000;
        playerLevel++;

        UpdateLevelText();

        Time.timeScale = 0f;

        if (levelUpPanel != null)
            levelUpPanel.SetActive(true);

        Debug.Log("Level Up! Current XP reset to 0.");
        abilityManager.ShowRandomAbilityCards();
        //pansamantala
        //StartCoroutine(HideLevelUpPanel());
    }

    private void UpdateLevelText()
    {
        if (levelText != null)
        {
            levelText.text = playerLevel.ToString();
            levelText1.text = playerLevel.ToString();
        }
    }
    //pansamantala
   /* private IEnumerator HideLevelUpPanel()
    {
        yield return new WaitForSeconds(5f);
        if (levelUpPanel != null)
            levelUpPanel.SetActive(false);
    }*/

}
