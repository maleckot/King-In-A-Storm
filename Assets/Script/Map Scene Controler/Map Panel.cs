using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MapPanel : MonoBehaviour
{


 
    

    public void selectBackMainMenu()
    {
        SceneManager.LoadScene("Map 1");
    }

    public void PressButton()
    {
        SceneManager.LoadScene("Main Menu");

    }
}

