using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProxiMine : MonoBehaviour, IWeapon
{
    private float minWeaponDPS = 1f; // Minimum damage
    private float maxWeaponDPS = 2f; // Maximum damage
    private float weaponDPS; // This weapon's DPS
    public Animator anim;
    [SerializeField] private MineSpawner mineSpawner;

    private int abilitySelectionCount = 0;

    private void Start()
    {
        anim = GetComponent<Animator>(); // Get the Animator component
        if (mineSpawner == null)
        {
            GameObject spawnerObject = GameObject.Find("Proximity mine 1"); // Find the spawner by its name
            if (spawnerObject != null)
            {
                mineSpawner = spawnerObject.GetComponent<MineSpawner>();
                if (mineSpawner == null)
                {
                    Debug.LogError("Proximity mine 1 found, but it does not have a MineSpawner component.");
                }
            }
            else
            {
                Debug.LogError("No GameObject named 'Proximity mine 1' found in the scene.");
            }
        }
    }

    private void Update()
    {

        weaponDPS = Random.Range(minWeaponDPS, maxWeaponDPS);


    }

    public void IncrementDPS()
    {
        abilitySelectionCount++; // Increase the selection count each time the ability is selected

        // If the ability has been selected more than once, increment the DPS
        if (abilitySelectionCount == 1 || abilitySelectionCount == 3 || abilitySelectionCount == 5)
        {
            minWeaponDPS += 100f; // Increment min DPS by 100
            maxWeaponDPS += 100f; // Increment max DPS by 100

            Debug.Log($"DPS Increased: Min DPS = {minWeaponDPS}, Max DPS = {maxWeaponDPS}");
        }
        else if (abilitySelectionCount == 2 || abilitySelectionCount == 4)
        {
            if (mineSpawner != null)
        {
            float decrement = 0.5f; // Amount to reduce the spawn interval
            mineSpawner.DecreaseSpawnInterval(decrement);
        }
        else
        {
            Debug.LogWarning("MineSpawner is not assigned to ProxiMine.");
        }
        }
        else
        {
            // This is the first time the ability has been selected, so we don't change the DPS
            Debug.Log("First selection of the Decay weapon. DPS remains the same.");
        }
    }

    public int GetAbilitySelectionCount()
    {
        Debug.Log($"ProxiMine selected {abilitySelectionCount} times.");
        return abilitySelectionCount;
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Monster"))
        {
            // Only apply damage if it's not the player
            if (!other.CompareTag("Player"))
            {
                EnemyController enemy = other.GetComponent<EnemyController>();
                BossController boss = other.GetComponent<BossController>();
                FinalBossController finalboss = other.GetComponent<FinalBossController>();

                Vector2 knockbackDirection = (other.transform.position - transform.position).normalized;
                float knockbackForce = 5f;

                if (enemy != null)
                {
                    enemy.StartTakingDamage(weaponDPS);
                    ApplyKnockback(other, knockbackDirection, knockbackForce);
                }
                else if (boss != null)
                {
                    boss.StartTakingDamage(weaponDPS);
                    ApplyKnockback(other, knockbackDirection, knockbackForce);
                }
                else if (finalboss != null)
                {
                    finalboss.StartTakingDamage(weaponDPS);
                    ApplyKnockback(other, knockbackDirection, knockbackForce);
                }
            }
        }
    }

    private void ApplyKnockback(Collider2D target, Vector2 direction, float initialForce)
    {
        Rigidbody2D rb = target.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            StartCoroutine(ApplyKnockbackCoroutine(rb, direction, initialForce));
        }
        else
        {
            Debug.LogWarning($"No Rigidbody2D found on {target.name}, unable to apply knockback.");
        }
    }

    private IEnumerator ApplyKnockbackCoroutine(Rigidbody2D rb, Vector2 direction, float initialForce)
    {
        float duration = 0.2f; // Duration of the knockback effect
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            float force = Mathf.Lerp(initialForce, 0, elapsedTime / duration); // Gradually reduce the force
            rb.AddForce(direction * force, ForceMode2D.Impulse);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Ensure the velocity is not continuously affected after knockback ends
        rb.velocity = Vector2.zero;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Monster"))
        {
            EnemyController enemy = other.GetComponent<EnemyController>();
            BossController boss = other.GetComponent<BossController>();
            FinalBossController finalboss = other.GetComponent<FinalBossController>();

            if (enemy != null)
            {
                enemy.StopTakingDamage();
            }
            else if (boss != null)
            {
                boss.StopTakingDamage();
            }
            else if (finalboss != null)
            {
                finalboss.StopTakingDamage();
            }
        }
    }
}
