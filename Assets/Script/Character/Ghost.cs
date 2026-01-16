using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ghost : MonoBehaviour
{
    public float Delay;
    private float DelaySeconds;
    public GameObject ghost;
    public bool isghost = false;


    void Start()
    {
        DelaySeconds = Delay;
    }

    // Update is called once per frame
    void Update()
    {
        if (isghost)
        {
            if (DelaySeconds > 0)
            {
                DelaySeconds -= Time.deltaTime;
            }
            else
            {
                
                GameObject Ghost = Instantiate(ghost, transform.position, transform.rotation);
                DelaySeconds = Delay;
                Sprite sprite = GetComponent<SpriteRenderer>().sprite;
                Ghost.transform.localScale = this.transform.localScale;
                Ghost.GetComponent<SpriteRenderer>().sprite = sprite;
                Destroy(Ghost, 1f);
            }
        }
       
    }
}
