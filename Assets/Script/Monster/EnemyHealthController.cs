using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealthController : MonoBehaviour
{
    private float _maxHealth = 100f;
    public float _currentHealth;
    [SerializeField] private float damagePerSecond = 10f; // DPS of enemy

    private bool isTakingDamage = false;

    private void Start()
    {
        _currentHealth = _maxHealth;
    }

    private void Update()
    {
        // Apply damage over time when the enemy is taking damage
        if (isTakingDamage)
        {
            _currentHealth -= damagePerSecond * Time.deltaTime;
            _currentHealth = Mathf.Clamp(_currentHealth, 0, _maxHealth);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Start taking damage when a weapon enters the trigger
        if (other.CompareTag("Weapons"))
        {
            isTakingDamage = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        // Stop taking damage when the weapon exits the trigger
        if (other.CompareTag("Weapons"))
        {
            isTakingDamage = false;
        }
    }
}
