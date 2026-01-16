using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class AxeWeapon : MonoBehaviour
{
    private float minWeaponDPS = 200f; // Minimum damage
    private float maxWeaponDPS = 200f; // Maximum damage
    private float weaponDPS; // This weapon's DPS
    public Animator anim;

    // Track how many times the ability has been selected
    private int abilitySelectionCount = 0;

    private void Start()
    {
        anim = GetComponent<Animator>(); // Get the Animator component
    }

    private void Update()
    {

        weaponDPS = Random.Range(minWeaponDPS, maxWeaponDPS);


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
                float knockbackForce = 0.00011f;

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
