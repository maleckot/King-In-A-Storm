using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float _maxHealth;
    public float _currentHealth;
    private bool isTakingDamage = false;
    private float damagePerSecond = 0; // This will store the damage per second value dynamically
    public Animator anim;
    public float moveSpeed = 5;
    private bool isDead = false; // To track if the enemy is dead

    [SerializeField] public float dps = 10f; // Enemy damage
    private Transform player; // Reference to the player
    private Vector2 direction; // Direction of movement

    [SerializeField] private GameObject[] expPrefabs;
    [SerializeField] private float expDropChance = 0.5f; // 50% chance to drop EXP
    [SerializeField] private float healthPotionDropChance = 0.5f;
    [SerializeField] private GameObject healthPotionPrefab;
    [SerializeField] private GameObject gemPrefab;
    [SerializeField] private float gemDropChance = 0.5f; // 50% chance to drop gem
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private float coinDropChance = 0.75f; // 75% chance to drop coin
    private bool hasDroppedExp = false;
    private bool hasDroppedHealthPotion = false;
    private bool hasDroppedGem = false;
    private bool hasDroppedCoin = false;
    public float death_wait;
    private float totalDamageThisSecond = 0f;
    private float damageTimer = 0f;
    public Player playerscript;

    private float healthIncrementTimer = 120f; // Timer to track 1-minute intervals
   private float healthIncrementAmount = 50f; // Health increment amount per minute
    private float dpsIncrementTimer = 120f;
    private float dpsIncrementAmount = 5f;
    private void Start()
    {
        playerscript = FindObjectOfType<Player>();

        _currentHealth = _maxHealth;
        player = GameObject.FindGameObjectWithTag("Player").transform; // Assume the player has the "Player" tag
    }

    private void Update()
    {
        if (isDead)
        {
            return; // Exit the update if the enemy is dead
        }

        IncrementHealthOverTime();
        IncrementDpsOverTime();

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

        // Make the enemy chase the player

        if (_currentHealth <= 0 && !hasDroppedExp)
        {
           
            hasDroppedExp = true;
            StartCoroutine(DestroyAfterDeath());
            anim.SetTrigger("Die");
            DropExperience();
            DropHealthPotion();
            DropGem();
            DropCoin();
            isDead = true;
            StartCoroutine(DestroyAfterDeath());
            anim.SetTrigger("Die");

        }
        if (isDead)
        {
            return; // Exit the update if the enemy is dead
        }
        ChasePlayer();
  

    }

    private void IncrementHealthOverTime()
    {
        // Increment the timer
        healthIncrementTimer += Time.deltaTime;

        // Check if 1 minute (60 seconds) has passed
        if (healthIncrementTimer >= 120f)
        {
            // Increment max health and current health
            _maxHealth += healthIncrementAmount;
            _currentHealth += healthIncrementAmount;

            Debug.Log($"Enemy HP increased by {healthIncrementAmount}. New Max HP: {_maxHealth}");

            // Reset the timer
            healthIncrementTimer = 0f;
        }
    }

    private void IncrementDpsOverTime()
    {
        dpsIncrementTimer += Time.deltaTime;

        // Increment DPS every 60 seconds (1 minute)
        if (dpsIncrementTimer >= 120f)
        {
            dps += dpsIncrementAmount;

            Debug.Log($"Enemy DPS increased by {dpsIncrementAmount}. New DPS: {dps}");

            dpsIncrementTimer = 0f;
        }
    }

    private void ChasePlayer()
    {
        // Calculate direction towards player
        Vector2 directionToPlayer = player.position - transform.position;

        // Make the enemy move towards the player
        direction = directionToPlayer.normalized * moveSpeed;  // Use normalized vector for movement

        // Flip the enemy to face the player based on the relative position
        FlipEnemyBasedOnMovement(directionToPlayer);

        // Move the enemy towards the player
        transform.Translate(direction * Time.deltaTime); // Adjust speed here as needed
    }

    private void FlipEnemyBasedOnMovement(Vector2 directionToPlayer)
    {
        if (directionToPlayer.x < 0) // Player is to the left
        {
            Vector3 enemyScale = transform.localScale;
            if (enemyScale.x < 0) // If the enemy is facing right, flip it
            {
                enemyScale.x = Mathf.Abs(enemyScale.x);
                transform.localScale = enemyScale;
            }
        }
        else if (directionToPlayer.x > 0) // Player is to the right
        {
            Vector3 enemyScale = transform.localScale;
            if (enemyScale.x > 0) // If the enemy is facing left, flip it
            {
                enemyScale.x = -Mathf.Abs(enemyScale.x);
                transform.localScale = enemyScale;
            }
        }
    }


    private IEnumerator DestroyAfterDeath()
    {

        Player playerController = GameObject.FindObjectOfType<Player>();
        if (playerController != null)
        {
            playerController.MonsterDefeated();  // Notify the player that a monster was defeated
        }
        yield return new WaitForSeconds(death_wait);

        Destroy(gameObject);
    }

    public void StartTakingDamage(float dps)
    {
        float additionaldamage = playerscript.GetUpgradeDamage();
        damagePerSecond = dps + (additionaldamage * 5f); // Apply the weapon's DPS
        isTakingDamage = true;

        anim.SetBool("isTakingDamage", isTakingDamage);

  
    }

    public void StopTakingDamage()
    {
        damagePerSecond = 0f;
        isTakingDamage = false;
        anim.SetBool("isTakingDamage", isTakingDamage);
    }



    public float GetDamagePerSecond()
    {
        return dps;
    }

    private void DropExperience()
    {
        // Check if the random chance for EXP drop is successful
        if (Random.value <= expDropChance) // Random.value returns a value between 0 and 1
        {
            // Select a random prefab from the expPrefabs array
            int randomIndex = Random.Range(0, expPrefabs.Length);

            // Instantiate the chosen EXP prefab at the enemy's position
            Instantiate(expPrefabs[randomIndex], transform.position, Quaternion.identity);

            Debug.Log("Enemy dropped an EXP item!");
        }
        else
        {
            Debug.Log("No EXP dropped.");
        }
    }
    private void DropHealthPotion()
    {
        // Check if the random chance for health potion drop is successful and that it hasn't already dropped
        if (!hasDroppedHealthPotion && Random.value <= healthPotionDropChance) // Random.value returns a value between 0 and 1
        {
            // Instantiate the health potion prefab at the enemy's position
            Instantiate(healthPotionPrefab, transform.position, Quaternion.identity);

            hasDroppedHealthPotion = true; // Mark that the health potion has been dropped

            Debug.Log("Enemy dropped a Health Potion!");
        }
        else
        {
            Debug.Log("No Health Potion dropped.");
        }
    }

    private void DropGem()
    {
        // Check if the random chance for gem drop is successful and that it hasn't already dropped
        if (!hasDroppedGem && Random.value <= gemDropChance) // Random.value returns a value between 0 and 1
        {
            // Instantiate the gem prefab at the enemy's position
            Instantiate(gemPrefab, transform.position, Quaternion.identity);

            hasDroppedGem = true; // Mark that the gem has been dropped

            Debug.Log("Enemy dropped a Gem!");
        }
        else
        {
            Debug.Log("No Gem dropped.");
        }
    }

    private void DropCoin()
    {
        // Check if the random chance for coin drop is successful and that it hasn't already dropped
        if (!hasDroppedCoin && Random.value <= coinDropChance) // Random.value returns a value between 0 and 1
        {
            // Instantiate the coin prefab at the enemy's position
            Instantiate(coinPrefab, transform.position, Quaternion.identity);

            hasDroppedCoin = true; // Mark that the coin has been dropped

            Debug.Log("Enemy dropped a Coin!");
        }
        else
        {
            Debug.Log("No Coin dropped.");
        }
    }


}
