using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthUpgrade : MonoBehaviour, IStats
{
    private float Health;
    private int statSelectionCount;

    public void UpgradeStats()
    {

        Health += 5;
        statSelectionCount++;
        Debug.Log("Health na upgrade! ito na ang bago mong health: " + Health);
    }

    public int GetAbilitySelectionCount()
    {
        Debug.Log($"Health selected {statSelectionCount} times.");
        return statSelectionCount;
    }
    public float GetHealth() {
        return Health;
    }
}
