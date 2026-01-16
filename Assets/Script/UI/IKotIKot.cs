using UnityEngine;

public class IkotIkot : MonoBehaviour
{

    public float rotationSpeed = 360f; // Rotation speed in degrees per second

    private Vector3 startPosition;


    void Start()
    {
        // Record the starting position of the boomerang
        startPosition = transform.position;

    }

    void Update()
    {
        // Rotate the boomerang around its local Z-axis for spinning
        transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);

  
    }
}
