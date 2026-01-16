using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class XPPickupYellow : MonoBehaviour
{
    private int xpAmount = 30;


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
