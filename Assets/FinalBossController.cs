using System.Collections;
using System.Net;
using UnityEngine;

public class FinalBossController : MonoBehaviour
{
    [SerializeField] private float _maxHealth = 1000f; // Final boss has higher health
    private float _currentHealth;

    private bool isTakingDamage = false;

    private float damagePerSecond = 0f; // This will store the damage per second value dynamically
    [SerializeField] private float moveSpeed = 2.5f;
    [SerializeField] private float attackRange = 4f; // Slightly increased range
    [SerializeField] private float attackCooldown = 3f;
    public float dps = 300f;
    private Transform player;
    private bool isAttacking = false;
    private float lastAttackTime = 0f;
    public Animator anim;
    private float totalDamageThisSecond = 0f;
    private float damageTimer = 0f;
    public Player playerscript;

    private void Start()
    {
        playerscript = FindObjectOfType<Player>();
        _currentHealth = _maxHealth;
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void Update()
    {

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
        if (!isAttacking && Time.time - lastAttackTime >= attackCooldown)
        {
            StartCoroutine(PerformAttack());
        }
    }

    private IEnumerator PerformAttack()
    {

        int attackType = Random.Range(1, 4);
        anim.SetInteger("AttackIndex", attackType);

        lastAttackTime = Time.time;

        yield return new WaitForSeconds(1f);

        anim.SetInteger("AttackIndex", 0); 
    }

    private void FlipBossBasedOnMovement(Vector2 directionToPlayer)
    {
        if (directionToPlayer.x > 0)
        {
            Vector3 bossScale = transform.localScale;
            if (bossScale.x > 0) // Flip left
            {
                bossScale.x = -bossScale.x;
                transform.localScale = bossScale;
            }
        }
        else if (directionToPlayer.x < 0)
        {
            Vector3 bossScale = transform.localScale;
            if (bossScale.x < 0) // Flip right
            {
                bossScale.x = -bossScale.x;
                transform.localScale = bossScale;
            }
        }
    }

    private IEnumerator DestroyAfterDeath()
    {
        float deathAnimationDuration = 2f; // Final boss has a longer death animation
        yield return new WaitForSeconds(deathAnimationDuration);

        Destroy(gameObject);
    }

    public void StartTakingDamage(float dps)
    {
        float additionaldamage = playerscript.GetUpgradeDamage();
        damagePerSecond = dps + (additionaldamage * 5f); // Apply the weapon's DPS
        isTakingDamage = true;
        anim.SetBool("Hurt", isTakingDamage);
        Debug.Log("Boss is taking damage" + _currentHealth);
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
