using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class ToxicTrail : MonoBehaviour, IWeapon
{
    private float minWeaponDPS = 20; // Minimum damage
    private float maxWeaponDPS = 30f; // Maximum damage
    private float weaponDPS; // This weapon's DPS
    public Animator anim;

    private int abilitySelectionCount = 0;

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
        if (abilitySelectionCount > 1)
        {
            minWeaponDPS += 20f; // Increment min DPS by 100
            maxWeaponDPS += 20f; // Increment max DPS by 100

            Debug.Log($"DPS Increased: Min DPS = {minWeaponDPS}, Max DPS = {maxWeaponDPS}");
        }
        else
        {
            // This is the first time the ability has been selected, so we don't change the DPS
            Debug.Log("First selection of the Decay weapon. DPS remains the same.");
        }
    }

    public int GetAbilitySelectionCount()
    {
        Debug.Log($"Toxic selected {abilitySelectionCount} times.");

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
                if (enemy != null)
                {
                    enemy.StartTakingDamage(weaponDPS);
                }
                else if (boss != null)
                {
                    boss.StartTakingDamage(weaponDPS);
                }
                else if (finalboss != null)
                {
                    finalboss.StartTakingDamage(weaponDPS);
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
