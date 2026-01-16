using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossController : MonoBehaviour
{
    [SerializeField] private float _maxHealth = 500f;
    public float _currentHealth;
    private bool isTakingDamage = false;
    private float damagePerSecond = 0f; // This will store the damage per second value dynamically
    public Animator anim;

    [SerializeField] private float dps = 300f; // Boss damage
    [SerializeField] private float attackRange = 3f; // Range within which the boss can attack
    [SerializeField] private float attackCooldown = 2f; // Time between attacks
    private float lastAttackTime = 0f; // Time of the last attack
    public Transform player; // Reference to the player

    [SerializeField] private float moveSpeed = 2f; // Boss movement speed
    private bool isAttacking = false; // To track if the boss is currently attacking
    private float totalDamageThisSecond = 0f;
    private float damageTimer = 0f;
    public Player playerscript;
    private void Start()
    {
        _currentHealth = _maxHealth;
        playerscript = FindObjectOfType<Player>();
        player = GameObject.FindGameObjectWithTag("Player").transform; // Assume the player has the "Player" tag
    }

    private void Update()
    {
        // Check health and handle damage
        if (isTakingDamage && damagePerSecond > 0f)
        {
            // Calculate the damage for this frame
            float damageThisFrame = damagePerSecond * Time.deltaTime;
            _currentHealth -= damageThisFrame;
            _currentHealth = Mathf.Clamp(_currentHealth, 0, _maxHealth);

            // Accumulate the damage over time
            totalDamageThisSecond += damageThisFrame;

            // Increment the timer
            damageTimer += Time.deltaTime;

            // Check if 1 second has passed
            if (damageTimer >= 0.1f)
            {
                // Spawn total accumulated damage number
                DamageNumberController.instance.SpawnDamage(totalDamageThisSecond, transform.position);

                // Reset the timer and accumulated damage
                damageTimer = 0f;
                totalDamageThisSecond = 0f;
            }
        }

        // Check health
        if (_currentHealth <= 0)
        {
            StartCoroutine(DestroyAfterDeath());
            anim.SetTrigger("Die");
            return;
        }

        // Handle boss behavior
        float distanceToPlayer = Vector2.Distance(player.position, transform.position);

        if (distanceToPlayer > attackRange)
        {
            ChasePlayer();
        }
        else
        {
            TryAttackPlayer();
        }
    }

    private void ChasePlayer()
    {
        Vector2 directionToPlayer = player.position - transform.position;

        transform.Translate(directionToPlayer.normalized * moveSpeed * Time.deltaTime);


        FlipBossBasedOnMovement(directionToPlayer);
    }


    private void TryAttackPlayer()
    {
        float distanceToPlayer = Vector2.Distance(player.position, transform.position);

        if (distanceToPlayer <= attackRange && !isAttacking)
        {
            
            if (Time.time - lastAttackTime >= attackCooldown)
            {
                StartCoroutine(PerformAttack());
            }
        }
        else if (!isAttacking) 
        {
            ChasePlayer();
        }
    }

    private IEnumerator PerformAttack()
    {
        isAttacking = true; 
        anim.SetBool("Attack", true);

        lastAttackTime = Time.time;

        yield return new WaitForSeconds(1.5f); 

        anim.SetBool("Attack", false); 
        isAttacking = false; 
    }


    private void FlipBossBasedOnMovement(Vector2 directionToPlayer)
    {
        if (directionToPlayer.x < 0) // Player is to the left
        {
            Vector3 bossScale = transform.localScale;
            if (bossScale.x < 0)
            {
                bossScale.x = Mathf.Abs(bossScale.x);
                transform.localScale = bossScale;
            }
        }
        else if (directionToPlayer.x > 0) // Player is to the right
        {
            Vector3 bossScale = transform.localScale;
            if (bossScale.x > 0)
            {
                bossScale.x = -Mathf.Abs(bossScale.x);
                transform.localScale = bossScale;
            }
        }
    }

    private IEnumerator DestroyAfterDeath()
    {
        float deathAnimationDuration = 1.5f; // Boss death animation duration
        yield return new WaitForSeconds(deathAnimationDuration);

        Destroy(gameObject);
    }

    public void StartTakingDamage(float dps)
    {
        float additionaldamage = playerscript.GetUpgradeDamage();
        damagePerSecond = dps + (additionaldamage * 5f); // Apply the weapon's DPS
        isTakingDamage = true;
        anim.SetBool("Hurt", isTakingDamage);
    }

    public void StopTakingDamage()
    {
        damagePerSecond = 0f;
        isTakingDamage = false;
        anim.SetBool("Hurt", isTakingDamage);
    }

    public float GetDamagePerSecond()
    {
        return dps;
    }
}
