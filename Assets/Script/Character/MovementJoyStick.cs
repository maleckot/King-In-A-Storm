using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class MovementJoyStick : MonoBehaviour
{
    public GameObject joystick;
    public GameObject joystickBG;
    public Vector2 joystickvec;

    private Vector2 joystickTouchpos;
    private Vector2 joystickOrinigalpos;
    private float joystickRadius;

    public Player playerController; // Reference to PlayerController script

    void Start()
    {
        joystickOrinigalpos = joystickBG.transform.position;
        joystickRadius = joystickBG.GetComponent<RectTransform>().sizeDelta.y / 4;
    }

    private void Update()
    {
        // Pass joystick vector to the player controller
        playerController?.UpdateMovement(joystickvec);
    }

    public void PointerDown()
    {
        joystick.transform.position = Input.mousePosition;
        joystickBG.transform.position = Input.mousePosition;
        joystickTouchpos = Input.mousePosition;
    }

    public void Drag(BaseEventData baseEventData)
    {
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
    }

    public void PointerUp()
    {
        joystickvec = Vector2.zero;
        joystick.transform.position = joystickOrinigalpos;
        joystickBG.transform.position = joystickOrinigalpos;
    }
    public void TriggerDash()
    {
        // Call Dash on the PlayerController
        playerController?.Dash();
    }
}

