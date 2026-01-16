using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthHeart : MonoBehaviour
{

    public Sprite fullheart, threefourthsheart, halftheartheart, onefourthsheart, emptyheart;

    Image heart;

    private void Awake() {
        heart = GetComponent<Image>();  
    
    }
    public void SetHeartImage(HeartStatus status)
    {
        switch (status)
        {

            case HeartStatus.Empty:
                heart.sprite = emptyheart;
                break;
            case HeartStatus.Onefourths:
                heart.sprite = onefourthsheart;
                break;
            case HeartStatus.Halftheart:
                heart.sprite = halftheartheart;
                break;
            case HeartStatus.Threefourths:
                heart.sprite = threefourthsheart;
                break;
            case HeartStatus.Full:
                heart.sprite = fullheart;
                break;
        }
    }


  
}

public enum HeartStatus{ 
    Empty = 0,
    Onefourths = 5,
    Halftheart = 10,
    Threefourths = 15,
    Full = 20,
}