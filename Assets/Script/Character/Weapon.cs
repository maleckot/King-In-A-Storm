using UnityEngine;

public class Weapon : MonoBehaviour
{
    public Transform player;  // Reference to the player (for flipping)
    private AimingJoyStick aimingJoyStick;  // Reference to AimingJoyStick script

    private void Start()
    {
        aimingJoyStick = player.GetComponent<AimingJoyStick>(); // Get the AimingJoyStick script on the player
    }

    void Update()
    {
        // Get the direction from the AimingJoyStick script
        Vector2 direction = aimingJoyStick.GetDirection();

        if (direction != Vector2.zero)
        {

        }
    }

    private void FlipWeapon(Vector2 direction)
    {
        // Flip weapon based on the direction (like how the player flips)
        Vector3 weaponScale = transform.localScale;
        weaponScale.x = direction.x > 0 ? Mathf.Abs(weaponScale.x) : -Mathf.Abs(weaponScale.x);
        transform.localScale = weaponScale;
    }
}
