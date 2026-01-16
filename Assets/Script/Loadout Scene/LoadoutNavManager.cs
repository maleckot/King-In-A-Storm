using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadoutNavMan : MonoBehaviour {
    public GameObject weaponPanel;
    public GameObject upgradePanel;
    public GameObject loadoutPanel;

    // Start is called before the first frame update
    void Start()
    {
        AudioManager.Instance.StopBGM();;
        AudioManager.Instance.PlayBGM(AudioManager.Instance.loadoutBGM);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void selectBackMainMenu() {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.buttonClickSFX);
        SceneManager.LoadScene("Main Menu");
    }

    public void selectBackLoadout() {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.buttonClickSFX);
        upgradePanel.SetActive(false);
        weaponPanel.SetActive(false);
        loadoutPanel.SetActive(true);
    }

    public void selectUpgrades() {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.buttonClickSFX);
        upgradePanel.SetActive(true);
        loadoutPanel.SetActive(false);
    }

    public void selectWeapons() {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.buttonClickSFX);
        weaponPanel.SetActive(true);
        loadoutPanel.SetActive(false);
    }
}
