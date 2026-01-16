using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealthBar : MonoBehaviour
{
    public GameObject heartprefab;
    public PlayerHealth playerHeath;

    List<HealthHeart> hearts = new List<HealthHeart>();

    public void Start() { 
        DrawHearts();
    }
    public void DrawHearts() {

        CleanHeart();

        float maxHealthRemainder = playerHeath.maxHealth % 20;
        int heartsTomake = (int)((playerHeath.maxHealth/20) + maxHealthRemainder);
        for (int i = 0; i < heartsTomake; i++) { 
        
            CreateEmptyHeart();
        }
        for (int i = 0; i < hearts.Count; i++) {

            float heartStatusRemainder = Mathf.Clamp(playerHeath.health - (i * 20),0,20);
            hearts[i].SetHeartImage((HeartStatus)heartStatusRemainder);

        }

    }

    public void CreateEmptyHeart() { 
    
            GameObject newHeart = Instantiate(heartprefab);
            newHeart.transform.SetParent(transform);

            HealthHeart heartComponent = newHeart.GetComponent<HealthHeart>();
            heartComponent.SetHeartImage(HeartStatus.Empty);
            hearts.Add(heartComponent);
    }


    public void CleanHeart() {

        foreach (Transform t in transform) { 
        
            Destroy(t.gameObject);
        
        }
        hearts = new List<HealthHeart>();
    }
    
}
