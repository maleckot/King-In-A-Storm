using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Xml;
public class DamageNumber : MonoBehaviour
{
    public TMP_Text damagetext;
    public float lifetime;
    private float lifeCounter;

    public float floatspeed = 1f;
    void Start()
    {
        lifeCounter = lifetime;    
    }

    // Update is called once per frame
    void Update()
    {
        if (lifeCounter > 0) { 
            lifeCounter -= Time.deltaTime;
            if (lifeCounter <= 0) { 
            
                Destroy(gameObject);
            }
        }

        transform.position += Vector3.up * floatspeed * Time.deltaTime;
    }
    public void Setup(int damageDisplay) {
        lifeCounter = lifetime;

        damagetext.text = damageDisplay.ToString();
    }
}
