using UnityEngine;

public class ProximityMine : MonoBehaviour
{
    public float explosionDuration = 0.3f;
    private Animator animator;
    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Monster"))
        {
            Explode();
        }
    }

    private void Explode()
    {
        if (animator != null)
        {
            animator.SetTrigger("Explode"); 
        }

        Destroy(gameObject, explosionDuration); 
    }
}