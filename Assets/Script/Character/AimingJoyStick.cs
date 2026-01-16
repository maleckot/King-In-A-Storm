using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class AimingJoyStick : MonoBehaviour
{
    public GameObject joystick;
    public GameObject joystickBG;
    public Transform arrow;
    public Transform player;
    public Vector2 joystickvec;  // Current joystick direction
    private Vector2 lastDirection; // Last movement direction

    private Vector2 joystickTouchpos;
    private Vector2 joystickOrinigalpos;
    private float joystickRadius;

    private bool isPaused = false;
    public void SetPauseState(bool paused)
    {
        isPaused = paused;
    }

    void Start()
    {
        joystickOrinigalpos = joystickBG.transform.position;
        joystickRadius = joystickBG.GetComponent<RectTransform>().sizeDelta.y / 4;
        lastDirection = Vector2.right; // Default to right if no direction has been set
    }

    public void PointerDown(BaseEventData baseEventData)
    {
        if (isPaused) return;

        PointerEventData pointerEventData = baseEventData as PointerEventData;
        Vector2 touchPos = pointerEventData.position;

        joystick.transform.position = touchPos;
        joystickBG.transform.position = touchPos;
        joystickTouchpos = touchPos;
    }

    public void Drag(BaseEventData baseEventData)
    {
        if (isPaused) return;

        PointerEventData pointerEventData = baseEventData as PointerEventData;
        Vector2 dragPos = pointerEventData.position;
        joystickvec = (dragPos - joystickTouchpos).normalized;

        float joystickDist = Vector2.Distance(dragPos, joystickTouchpos);

        if (joystickDist < joystickRadius)
        {
            joystick.transform.position = joystickTouchpos + joystickvec * joystickDist;
        }
        else
        {
            joystick.transform.position = joystickTouchpos + joystickvec * joystickRadius;
        }

        if (joystickvec != Vector2.zero)
        {
            lastDirection = joystickvec; // Update last known direction

            float angle = Mathf.Atan2(joystickvec.y, joystickvec.x) * Mathf.Rad2Deg;
            arrow.rotation = Quaternion.Euler(0, 0, angle + (player.localScale.x < 0 ? 180 : 0));

            float arrowDistance = 3f;

            Vector3 direction = new Vector3(joystickvec.x, joystickvec.y, 0).normalized;
            Vector3 arrowOffset = direction * arrowDistance;

            // Player flip
            Vector3 playerScale = player.localScale;
            playerScale.x = direction.x > 0 ? Mathf.Abs(playerScale.x) : -Mathf.Abs(playerScale.x);
            player.localScale = playerScale;

            arrow.position = player.position + arrowOffset;
        }
    }

    public void PointerUp(BaseEventData baseEventData)
    {
        if (isPaused) return;

        joystickvec = Vector2.zero;
        joystick.transform.position = joystickOrinigalpos;
        joystickBG.transform.position = joystickOrinigalpos;
    }

    public Vector2 GetDirection()
    {
        return joystickvec != Vector2.zero ? joystickvec : lastDirection;
    }
}