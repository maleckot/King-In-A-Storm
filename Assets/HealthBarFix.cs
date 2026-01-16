using UnityEngine;

public class HealthBarFollow : MonoBehaviour
{
    public Transform target; // Assign your character or object here
    private Vector3 offset; // Customize the offset in Inspector or during runtime

    void Start()
    {
        if (target != null)
            offset = transform.position - target.position;
    }

    void LateUpdate()
    {
        if (target != null)
        {
            // Follow the target's position while maintaining offset
            transform.position = target.position + offset;

            // Keep the health bar's rotation fixed
            transform.rotation = Quaternion.identity;
        }
    }
}
