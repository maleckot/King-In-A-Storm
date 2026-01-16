using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class UpgradeContainer : ScriptableObject
{

    public new string name;
    public string description;
    public Sprite Icon;
    public string Cost;
    public string Stat;
    public string Statlabel;
    public int CurrentLevel = 1;     // Tracks the current level of the stat
    public int MaxLevel = 5;         // Maximum level for the stat
    public List<string> UpgradeProgress = new List<string>(); // Descriptions for each level (1-5)

    public bool IsMaxLevel() {
        return CurrentLevel >= MaxLevel;
    }
}
