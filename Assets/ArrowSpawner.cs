using System.Collections;
using UnityEngine;

public class ArrowSpawner : MonoBehaviour
{
    public GameObject arrowPrefab;
    public float arrowShotDelay = 0.2f; // Delay between each arrow in a burst
    public float burstInterval = 2f; // Delay between bursts
    private bool canShoot = true; // To prevent overlapping bursts

    private AimingJoyStick aimingJoystick; // Reference to the aiming joystick for direction
    public Transform player; // Reference to the player transform to know where to spawn the arrow

    void Start()
    {
        aimingJoystick = FindObjectOfType<AimingJoyStick>();
        if (aimingJoystick == null)
        {
            Debug.LogError("AimingJoyStick not found!");
        }

        if (player == null)
        {
            Debug.LogError("Player transform not assigned!");
        }
    }

    void Update()
    {
        if (canShoot)
        {
            StartCoroutine(ShootBurst());
        }
    }

    private IEnumerator ShootBurst()
    {
        canShoot = false; // Prevent overlapping bursts

        for (int i = 0; i < 3; i++) // Shoot 3 arrows in quick succession
        {
            ShootArrow();
            yield return new WaitForSeconds(arrowShotDelay);
        }

        yield return new WaitForSeconds(burstInterval); // Wait before the next burst
        canShoot = true; // Allow the next burst
    }

    void ShootArrow()
    {
        Vector2 direction = aimingJoystick.GetDirection();
        if (direction != Vector2.zero) // Only shoot if there's a valid direction
        {
            GameObject arrow = Instantiate(arrowPrefab, player.position, Quaternion.identity);
            arrow.transform.up = direction; // Set the arrow's rotation based on the aiming direction
        }
    }
}
