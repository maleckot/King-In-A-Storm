using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeteorWeapon : MonoBehaviour, IWeapon
{
    private float minWeaponDPS = 10; // Minimum damage
    private float maxWeaponDPS = 20; // Maximum damage
    private float weaponDPS; // This weapon's DPS
    public Animator anim;

    private int abilitySelectionCount = 0;
    float knockbackForce = 0.0001f;

    private void Start()
    {
        anim = GetComponent<Animator>(); // Get the Animator component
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
            minWeaponDPS += 5f; // Increment min DPS by 100
            maxWeaponDPS += 5f; // Increment max DPS by 100

            Debug.Log($"DPS Increased: Min DPS = {minWeaponDPS}, Max DPS = {maxWeaponDPS}");
        }
        else if (abilitySelectionCount == 2 || abilitySelectionCount == 4)
        {
            float baseKnockbackIncrement = 0.00001f;
            knockbackForce += baseKnockbackIncrement * abilitySelectionCount;
            Debug.Log("Level 2,4 meteor");
            Debug.Log("ito ang kb force: " + knockbackForce);
        }
        else
        {
            // This is the first time the ability has been selected, so we don't change the DPS
            Debug.Log("First selection of the Decay weapon. DPS remains the same.");
        }
    }

    public int GetAbilitySelectionCount()
    {
        Debug.Log($"Meteor selected {abilitySelectionCount} times.");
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
              

                if (enemy != null)
                {
                    ApplyKnockback(other, knockbackDirection, knockbackForce);
                    enemy.StartTakingDamage(weaponDPS);
                }
                else if (boss != null)
                {
                    ApplyKnockback(other, knockbackDirection, knockbackForce);
                    boss.StartTakingDamage(weaponDPS);
                }
                else if (finalboss != null)
                {
                    ApplyKnockback(other, knockbackDirection, knockbackForce);
                    finalboss.StartTakingDamage(weaponDPS);
                    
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
        float duration = 0.15f; // Duration of the knockback effect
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
