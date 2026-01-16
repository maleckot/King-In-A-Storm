using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Toxic : MonoBehaviour
{
    public float Delay;
    private float DelaySeconds;
    public GameObject trail;
    public GameObject toxictrailcontroller;

    void Start()
    {
        DelaySeconds = Delay;
    }

    // Update is called once per frame
    void Update()
    {
        if (toxictrailcontroller.activeSelf)
        {
            if (DelaySeconds > 0)
            {
                DelaySeconds -= Time.deltaTime;
            }
            else
            {
                GameObject Ghost = Instantiate(trail, transform.position, transform.rotation);
                DelaySeconds = Delay;
                Destroy(Ghost, 2f);
            }
        }

    }
}
