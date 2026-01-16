using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class XPPickupBlue : MonoBehaviour
{
    private int xpAmount = 60;


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            ExpManager xpManager = FindObjectOfType<ExpManager>();
            if (xpManager != null)
            {
                xpManager.AddXP(xpAmount);
            }
            Destroy(gameObject);

            Debug.Log("Nakakuha ka ng XP" + xpAmount);
        }
        Debug.Log("Di-Nakakuha ka ng XP" + xpAmount);
    }
}
