using UnityEngine;

public class PiercingArrow : MonoBehaviour
{
    public float speed = 20f; // Speed of the arrow
    public float lifeTime = 5f; // Duration before the arrow is destroyed

    private void Start()
    {
        // Destroy this arrow after `lifeTime` seconds to ensure it doesn't exist forever
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        // Move the arrow forward based on its current rotation and speed
        transform.position += transform.up * speed * Time.deltaTime;
    }
}