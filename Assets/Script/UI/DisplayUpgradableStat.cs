using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DisplayUpgradableStat : MonoBehaviour
{

    public UpgradeContainer upgradeContainer;
    public TextMeshProUGUI Name;
    public TextMeshProUGUI label;
    public Image Icon;


    // Start is called before the first frame update
    void Start()
    {

        UpdateUI();
    }
    private void Update()
    {
        UpdateUI();

    }

    public void UpdateUI() {
        Name.text = upgradeContainer.name;
        label.text = upgradeContainer.Statlabel;
        Icon.sprite = upgradeContainer.Icon;
    }
}
