using UnityEngine;
using System;

public class Boomerang : MonoBehaviour
{
    public float forwardSpeed = 10f;  // Speed while going forward
    public float returnSpeed = 15f;   // Speed while returning
    public float returnTime = 2f;     // Time before it starts returning
    private Vector3 initialTargetPosition;
    private float timer = 0f;
    private Transform player;
    public Action onReturn; // Delegate to notify return

    private bool isReturning = false;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer < returnTime && !isReturning)
        {
            // Move boomerang towards the target position
            transform.position = Vector3.MoveTowards(transform.position, initialTargetPosition * 2, forwardSpeed * Time.deltaTime);
        }
        else
        {
            isReturning = true;
            // Move boomerang back to the player with return speed
            transform.position = Vector3.MoveTowards(transform.position, player.position, returnSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.position, player.position) < 0.2f)
            {
                NotifyReturn();
                Destroy(gameObject);
            }
        }
    }

    public void ThrowBoomerang(Vector3 startPosition, Vector3 targetPosition)
    {
        timer = 0f;
        isReturning = false;
        transform.position = startPosition;
        initialTargetPosition = targetPosition;
    }

    private void NotifyReturn()
    {
        // Invoke the return action to inform the boomerang spawner
        onReturn?.Invoke();
    }
}