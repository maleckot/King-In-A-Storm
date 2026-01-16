using UnityEngine;

public class AbilityThrower : MonoBehaviour
{
    [Header("Throw Settings")]
    [SerializeField] private GameObject throwablePrefab; // The object to be thrown
    [SerializeField] private float throwForce = 10f; // How hard the object is thrown
    [SerializeField] private Transform throwOrigin; // Where the object is spawned (e.g., player's hand)

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) // Trigger the throw when pressing the space key
        {
            ThrowAbility();
        }
    }

    private void ThrowAbility()
    {
        if (throwablePrefab && throwOrigin)
        {
            // Create the throwable object at the throwOrigin position
            GameObject thrownObject = Instantiate(throwablePrefab, throwOrigin.position, Quaternion.identity);

            // Get the ThrowableObject script attached to the new object
            ThrowableObject throwable = thrownObject.GetComponent<ThrowableObject>();

            if (throwable != null)
            {
                // Calculate direction towards mouse position (for aiming)
                Vector2 throwDirection = (Camera.main.ScreenToWorldPoint(Input.mousePosition) - throwOrigin.position);

                // Normalize the direction to ensure uniform throw speed in all directions
                throwable.Throw(throwDirection.normalized, throwForce);
            }
        }
    }
}
