using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System;

public class ArmorUpgrade : MonoBehaviour, IStats
{
    private float armorValue;
     private int statSelectionCount = 0;

    public void UpgradeStats()
    {

        statSelectionCount++;

        armorValue += 2;
        Debug.Log("Armor upgraded! New armor: " + armorValue);
    }

    public int GetAbilitySelectionCount()
    {
        Debug.Log($"Armor selected {statSelectionCount} times.");
        return statSelectionCount;
    }

    public float GetArmor()
    {
        return armorValue;
    }
}
