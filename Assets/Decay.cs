using System.Collections;
using System.Collections.Generic;
using UnityEngine;




public class Decay : MonoBehaviour, IWeapon
{
    private float minWeaponDPS = 10f; // Minimum damage
    private float maxWeaponDPS = 20f; // Maximum damage
    private float weaponDPS; // This weapon's DPS
    public Animator anim;


    // Track if the ability has been selected before
    // Track how many times the ability has been selected
    private int abilitySelectionCount = 0;


    private void Start()
    {
        anim = GetComponent<Animator>(); // Get the Animator component

        if (this is IWeapon)
        {
            Debug.Log("Decay correctly implements IWeapon.");
        }
        else
        {
            Debug.LogWarning("Decay does not implement IWeapon.");
        }
    }

    public int GetAbilitySelectionCount()
    {
        Debug.Log($"Decay selected {abilitySelectionCount} times.");

        return abilitySelectionCount;
    }
    private void Update()
    {

        weaponDPS = Random.Range(minWeaponDPS, maxWeaponDPS);


    }

    public void IncrementDPS()
    {

        Debug.Log("Decay Decay increment nag call");
        abilitySelectionCount++; // Increase the selection count each time the ability is selected

        // If the ability has been selected more than once, increment the DPS
        if (abilitySelectionCount == 1 || abilitySelectionCount == 3 || abilitySelectionCount == 5)
        {
            minWeaponDPS += 10f; // Increment min DPS by 100
            maxWeaponDPS += 10f; // Increment max DPS by 100
            

            Debug.Log($"Axe DPS Increased: Min DPS = {minWeaponDPS}, Max DPS = {maxWeaponDPS}");
        }
        else if (abilitySelectionCount == 2 || abilitySelectionCount == 4)
        {
            transform.localScale += new Vector3(0.1f, 0.1f, 0.1f);
            Debug.Log("Scale for Decay: " + abilitySelectionCount);
        }
        else
        {
            // This is the first time the ability has been selected, so we don't change the DPS
            Debug.Log("First selection of the Axe weapon. DPS remains the same.");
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
