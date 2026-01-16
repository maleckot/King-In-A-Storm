using UnityEngine;

public class ThrowableObject : MonoBehaviour
{
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // This method is called to throw the object by applying force
    public void Throw(Vector2 direction, float force)
    {
        rb.isKinematic = false; // Ensure the object is affected by physics
        rb.AddForce(direction * force, ForceMode2D.Impulse); // Apply the throw force
    }

    // When colliding, destroy the object (or implement other behaviors like damage)
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(gameObject); // Destroy the object upon collision (simple behavior)
    }
}
