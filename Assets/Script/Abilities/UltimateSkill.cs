using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UltimateSkill : MonoBehaviour
{
    public GameObject ultimateSkillObject; // Drag the ultimate skill object here in the Inspector
    public HeatMeter heatMeter; // Reference to the HeatMeter script
    public float skillDuration = 1.5f; // Duration for the ultimate skill effect

    private void Start()
    {
        if (ultimateSkillObject != null)
        {
            ultimateSkillObject.SetActive(false); // Ensure the ultimate skill object is inactive at the start
        }
    }

    public void ActivateUltimateSkill()
    {
        // Check if the heat meter is maxed out
        if (heatMeter != null && heatMeter.IsHeatFull())
        {
            // Activate the ultimate skill
            if (ultimateSkillObject != null)
            {
                ultimateSkillObject.SetActive(true);
                StartCoroutine(DeactivateUltimateSkill());
            }

            // Reset the heat meter
            heatMeter.ResetHeat();
        }
    }

    private IEnumerator DeactivateUltimateSkill()
    {
        yield return new WaitForSeconds(skillDuration);

        if (ultimateSkillObject != null)
        {
            ultimateSkillObject.SetActive(false); // Deactivate the ultimate skill
        }
    }
}
