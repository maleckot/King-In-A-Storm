using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public Transform player;

    private void Update()
    {
        if (player != null)
        {
            // Match the position of the player
            transform.position = player.position;

            // Keep the scale constant, specifically setting scale.x to 5
            Vector3 fixedScale = transform.localScale;
            fixedScale.x = 5;
            transform.localScale = fixedScale;
        }
    }
}
