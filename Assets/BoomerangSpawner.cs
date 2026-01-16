using UnityEngine;

public class BoomerangSpawner : MonoBehaviour
{
    public GameObject boomerangPrefab;
    public float throwInterval = 5f;
    private bool canThrow = true;

    private AimingJoyStick aimingJoystick;

    void Start()
    {
        aimingJoystick = FindObjectOfType<AimingJoyStick>();
        if (aimingJoystick == null)
        {
            Debug.LogError("AimingJoyStick script not found in the scene!");
        }
    }

    void Update()
    {
        if (canThrow && aimingJoystick != null)
        {
            ThrowBoomerang();
        }
    }

    void ThrowBoomerang()
    {
        Vector2 aimingDirection = aimingJoystick.GetDirection();
        if (aimingDirection != Vector2.zero)
        {
            canThrow = false;

            GameObject boomerang = Instantiate(boomerangPrefab, transform.position, Quaternion.identity);
            Boomerang boomerangScript = boomerang.GetComponent<Boomerang>();

            if (boomerangScript != null)
            {
                boomerangScript.onReturn = OnBoomerangReturn;
                Vector3 targetPosition = (Vector3)aimingDirection.normalized * 10f + transform.position;
                boomerangScript.ThrowBoomerang(transform.position, targetPosition);
            }
        }
    }

    void OnBoomerangReturn()
    {
        Invoke("EnableThrowing", throwInterval);
    }

    void EnableThrowing()
    {
        canThrow = true;
    }
}