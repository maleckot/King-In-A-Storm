using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class XPPickup : MonoBehaviour
{
    [SerializeField] private int xpAmount;



    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Exp"))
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
