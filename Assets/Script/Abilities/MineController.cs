using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MineController : MonoBehaviour
{
    public float Delay;
    private float DelaySeconds;
    public GameObject Mineprefab;
    public GameObject AbilityPrefab;
    public Mine mine;
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (AbilityPrefab.activeSelf)
        {
            if (DelaySeconds > 0)
            {
                DelaySeconds -= Time.deltaTime;
            }
            
        }

    }
}
