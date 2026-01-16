using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SQLite4Unity3d;
using System.Linq;
public class HealthController : MonoBehaviour
{
    private float _baseMaxHealth; // Base max health
    public float _currentHealth;

    [SerializeField] private float additionalHealthStat;
    private float _temporaryMaxHealth;

    // Armor percentage from 0 to 100
    [SerializeField] private Image _healthBarFill;
    [SerializeField] private GameObject gameOverPanel;

    private float damagePerSecond = 0f;
    private bool isTakingDamage = false;
    private List<float> activeDamageSources = new List<float>();
    [SerializeField] private GameOverManager gameOverManager;

    [SerializeField] private float healingAmount = 20f;

    [SerializeField] private float armorPercentage;
    [SerializeField] private float healthRegenAmount; // Health to regenerate per tick
    [SerializeField] private float regenInterval; // How often to regenerate health
    private float regenTimeElapsed = 0f;
    private string databaseName = "PlayerDatabase.db";
    private SQLiteConnection dbConnection;
    public ArmorUpgrade ArmorUpgrade;
    public HealthUpgrade HealthUpgrade;
    public RegenUpgrade RegenUpgrade;

    private void Start()
    {
        string path = System.IO.Path.Combine(Application.persistentDataPath, databaseName);
        dbConnection = new SQLiteConnection(path, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.FullMutex);

        PlayerTable playerTable = dbConnection.Table<PlayerTable>().FirstOrDefault();
        PlayerStats playerStats = dbConnection.Table<PlayerStats>().FirstOrDefault(pw => pw.PlayerId == playerTable.PlayerId);

        // These should only be set once
        _baseMaxHealth = playerStats.Health;
        armorPercentage = playerStats.Armor;
        healthRegenAmount = playerStats.HealthRegen;
        regenInterval = 10 - playerStats.HealthRegenLevel;

        // Initial max health calculation
        RecalculateMaxHealth();
        _currentHealth = _temporaryMaxHealth;

        Debug.Log($"Initial Temporary Max Health: {_temporaryMaxHealth}");
    }

    private void Update()
    {

        if (_currentHealth <= 0)
        {
            TriggerGameOver();
            return;
        }
        UpdateHealthStatsFromUpgrades();

        // Update health bar
        _healthBarFill.fillAmount = _currentHealth / _temporaryMaxHealth;

        // Apply damage from all active sources
        if (isTakingDamage)
        {
            ApplyDamageOverTime();
        }

        // Health regeneration logic
        RegenerateHealthOverTime();

    }

    private void UpdateHealthStatsFromUpgrades()
    {
        PlayerTable playerTable = dbConnection.Table<PlayerTable>().FirstOrDefault();
        PlayerStats playerStats = dbConnection.Table<PlayerStats>().FirstOrDefault(pw => pw.PlayerId == playerTable.PlayerId);
        float newAdditionalHealthStat = HealthUpgrade.GetHealth();  // Ensure any new stats are added to database stats
        if (additionalHealthStat != newAdditionalHealthStat)
        {
            additionalHealthStat = newAdditionalHealthStat;
            RecalculateMaxHealth();
            Debug.Log($"ilovemylifetangina {newAdditionalHealthStat}");
        }

        armorPercentage += ArmorUpgrade.GetArmor();

    }

    private void RecalculateMaxHealth()
    {
        _temporaryMaxHealth = _baseMaxHealth + additionalHealthStat;
        _currentHealth = Mathf.Clamp(_currentHealth, 0, _temporaryMaxHealth);

       
    }

    private void ApplyDamageOverTime()
    {
        damagePerSecond = activeDamageSources.Sum();
        float damageReduction = damagePerSecond * (armorPercentage / 300f);
        float effectiveDamage = damagePerSecond - damageReduction;
        effectiveDamage = Mathf.Max(effectiveDamage, 0);

        Debug.Log($"Damage Reduction mo kada dps: {damageReduction}");

        _currentHealth -= effectiveDamage * Time.deltaTime;
        _currentHealth = Mathf.Clamp(_currentHealth, 0, _temporaryMaxHealth);
    }

    private void RegenerateHealthOverTime()
    {
        PlayerTable playerTable = dbConnection.Table<PlayerTable>().FirstOrDefault();
        PlayerStats playerStats = dbConnection.Table<PlayerStats>().FirstOrDefault(pw => pw.PlayerId == playerTable.PlayerId);

        if (_currentHealth < _temporaryMaxHealth)
        {
            healthRegenAmount = playerStats.HealthRegen + RegenUpgrade.GetRegen();
            float totalregenamount = healthRegenAmount;
            regenInterval = playerStats.HealthRegenLevel + RegenUpgrade.GetRegenInterval();
            Debug.Log($"Ito yung health regen mo potang ina mo {regenInterval}");

            regenTimeElapsed += Time.deltaTime;
            if (regenTimeElapsed >= regenInterval)
            {        
                Debug.Log($"Ito yung health regen mo potang ina mo {totalregenamount}");
                HealPlayer(totalregenamount);
                regenTimeElapsed = 0f;
            }
        }
    }

    private void TriggerGameOver()
    {
        if (gameOverManager != null)
        {
            gameOverManager.TriggerGameOver();
        }
        else
        {
            Debug.LogWarning("GameOverManager not assigned. Cannot trigger Game Over!");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Monster"))
        {
            // Similarly handle enemies or damaging objects
            HandleDamageSource(other.gameObject, true);
        }
        else if (other.gameObject.CompareTag("HealthPotion"))
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.itemPickUpSFX);
            HealPlayer(healingAmount); // Heal the player when picking up a health potion
            Destroy(other.gameObject); // Destroy the health potion after being picked up
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Monster"))
        {
            // Similarly handle enemies or damaging objects
            HandleDamageSource(other.gameObject, false);
        }
    }

    private void HandleDamageSource(GameObject source, bool isEntering)
    {
        float damage = GetDamageFromSource(source);

        if (isEntering)
        {
            activeDamageSources.Add(damage);
            isTakingDamage = true;
        }
        else
        {
            activeDamageSources.Remove(damage);

            if (activeDamageSources.Count == 0)
            {
                isTakingDamage = false;
            }
        }
    }

    private float GetDamageFromSource(GameObject source)
    {
        // Extract this logic to avoid repeated code
        EnemyController enemy = source.GetComponent<EnemyController>();
        BossController boss = source.GetComponent<BossController>();
        LaserDamage laser = source.GetComponent<LaserDamage>();
        FinalBossController finalBoss = source.GetComponent<FinalBossController>();
        BossAttackDamage finalBossAttack = source.GetComponent<BossAttackDamage>();

        float damage = 0f;

        if (enemy != null)
        {
            damage = enemy.GetDamagePerSecond();
        }
        else if (boss != null)
        {
            damage = boss.GetDamagePerSecond();
        }
        else if (laser != null)
        {
            damage = laser.GetDamagePerSecond();
        }
        else if (finalBoss != null)
        {
            damage = finalBoss.GetDamagePerSecond();
        }
        else if (finalBossAttack != null)
        {
            damage = finalBossAttack.GetDamagePerSecond();
        }

        return damage;
    }

    public bool IsTakingDamage()
    {
        return isTakingDamage;
    }

    private void HealPlayer(float amount)
    {
     //   AudioManager.Instance.PlaySFX(AudioManager.Instance.coin);

        _currentHealth += amount;
        _currentHealth = Mathf.Clamp(_currentHealth, 0, _temporaryMaxHealth);
        Debug.Log("Player healed by " + amount);
    }
}