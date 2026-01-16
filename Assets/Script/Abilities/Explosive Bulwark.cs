using UnityEngine;

public class Mine : MonoBehaviour, IWeapon

{
    public Animator anim;
    private float weaponDPS = 20; // This weapon's DPS
    private float attackSpeed = 20f;
    private float attackCooldownTimer = 0f; // Tracks the time since the last attack

    private int abilitySelectionCount = 0;

    private bool explode = false;
    private void Start()
    {
        if (anim == null)
        {
            anim = GetComponent<Animator>();
        }
    }
    private void Update()
    {
        // Only update cooldown timer when it's not already in cooldown
        if ((attackCooldownTimer < attackSpeed) && explode == true)
        {
            attackCooldownTimer += Time.deltaTime; // Increase timer by deltaTime
        }

        // Trigger animation when cooldown timer has passed
        if ((attackCooldownTimer >= attackSpeed) && explode == true)
        {
            anim.SetTrigger("Shield");

            // Reset cooldown timer and other flags
            attackCooldownTimer = 0f;
            explode = false;
            anim.SetBool("Exploded", false);
        }

        Debug.Log(attackCooldownTimer); // Debugging the timer
    }

    public void IncrementDPS()
    {
        abilitySelectionCount++; // Increase the selection count each time the ability is selected

        // If the ability has been selected more than once, increment the DPS
        if (abilitySelectionCount == 1 || abilitySelectionCount == 3 || abilitySelectionCount == 5)
        {
            weaponDPS += 100f;// Increment min DPS by 100
          

            Debug.Log($"DPS Increased: Min DPS = {weaponDPS}, Max DPS = {weaponDPS}");
        }
        else if (abilitySelectionCount == 2 || abilitySelectionCount == 4)
        {
            attackSpeed -= 0.5f * abilitySelectionCount;
            Debug.Log("attackspeed for bulwark: " + attackSpeed);
        }
        else
        {
            // This is the first time the ability has been selected, so we don't change the DPS
            Debug.Log("First selection of the Decay weapon. DPS remains the same.");
        }
    }

    public int GetAbilitySelectionCount()
    {
        Debug.Log($"bulwark selected {abilitySelectionCount} times.");

        return abilitySelectionCount;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Monster") && explode == false)
        {
            // Trigger explosion animation
            anim.SetTrigger("Explode");

            // Set flags related to explosion
            explode = true;
            anim.SetBool("Exploded", true);

            // This does NOT increment attackCooldownTimer anymore, to avoid unwanted increments
        }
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
