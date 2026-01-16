using UnityEngine;

public class Meteor : MonoBehaviour
{
    public float weaponDPS = 500f; // This weapon's DPS
    public float attackSpeed = 5f;
    public float attackCooldownTimer = 5f; // Tracks the time since the last attack
    public Animator anim;

    private void Start()
    {
        anim = GetComponent<Animator>(); // Get the Animator component
    }

    private void Update()
    {
        // Increment the cooldown timer based on the time that has passed since the last frame
        attackCooldownTimer += Time.deltaTime;

        // Check if enough time has passed since the last attack (attackSpeed)
        if (attackCooldownTimer >= attackSpeed)
        {
            // Trigger the attack animation when the cooldown is over
            anim.SetBool("Attack", true);

            // Reset the attack cooldown timer after the attack animation
            attackCooldownTimer = 0f; // Reset the timer to start counting for the next attack
        }
        else
        {
            // Stop the attack animation if we are not within the attack window
            anim.SetBool("Attack", false);
        }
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

                if (enemy != null)
                {
                    enemy.StartTakingDamage(weaponDPS);
                }
                else if (boss != null)
                {
                    boss.StartTakingDamage(weaponDPS);

                }
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Monster"))
        {
            EnemyController enemy = other.GetComponent<EnemyController>();
            BossController boss = other.GetComponent<BossController>();

            if (enemy != null)
            {
                enemy.StopTakingDamage();
            }
            else if (boss != null)
            {
                boss.StopTakingDamage();

            }
        }
    }
}
