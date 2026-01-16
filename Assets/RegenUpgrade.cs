using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RegenUpgrade : MonoBehaviour, IStats
{
    private int statSelectionCount;
    private float Regen;
    private float regenInterval;
    public void UpgradeStats()
    {
        Regen += 1;
        regenInterval += 1;
        statSelectionCount++;
        Debug.Log("Regen na upgrade! ito na ang bago mong regen: " + Regen);
    }
    public float GetRegen() { 
        return Regen;
    }
    public float GetRegenInterval() {
       return regenInterval;
    }

    public int GetAbilitySelectionCount()
    {
        Debug.Log($"Regen selected {statSelectionCount} times.");
        return statSelectionCount;
    }

}
