using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class Player : MonoBehaviour
{
    public Ghost ghost;
    public Toxic trail;
    public Animator anim;
    public Button dashButton;
    private float moveSpeed;
    public float dashSpeed = 50f;
    public float dashDuration = 0.5f;
    public float dashCooldown = 15f;

    private Vector2 moveDirection;
    private Vector3 dashDirection;
    private float dashTimeRemaining = 0f;
    private float dashCooldownRemaining = 0f;
    private bool isDead = false;
    private bool isDashing = false;
    private HealthController healthController;

    public MovementJoyStick movementJoystick;
    public AimingJoyStick aimingJoystick;
    [SerializeField] public Timer timerScript;

    // Boundaries
    public float mapMinX = 0f;
    public float mapMaxX = 6200f;
    public float mapMinY = 0f;
    public float mapMaxY = 3200f;

    // UI Elements
    public TMP_Text coinText;
    public TMP_Text gemText;
    public TMP_Text coinText1;
    public TMP_Text gemText1;
    public TMP_Text monsterDefeatedText;
    public TMP_Text timerText;
    private float elapsedTime = 0f;
    private bool timerActive = true;

    private int coinsCollected = 0;
    private int gemsCollected = 0;
    private int monstersDefeated = 0;
    public DamageUpgrade damageupgrade;
    public SpeedUpgrade speedupgrade;
    public MagnetUpgrade magnetupgrade;
    [SerializeField] private CircleCollider2D expPickupCollider; // Reference to the experience pick-up collider
    
    private void Start()
    {
        healthController = GetComponent<HealthController>();
        anim = GetComponent<Animator>();
      
        if (dashButton != null)
        {
            dashButton.interactable = true;
        }

        if (movementJoystick == null)
        {
            movementJoystick = FindObjectOfType<MovementJoyStick>();
        }

        if (aimingJoystick == null)
        {
            aimingJoystick = FindObjectOfType<AimingJoyStick>();
        }
        Debug.Log($"ScaleIncrement mong gago ka upgrade mo tong gago ka{magnetupgrade.GetMagnetUpgrade()}");


    }
   

    public void UpdateMovement(Vector2 direction)
    {
        if (isDead) return;
        moveDirection = direction;

        if (moveDirection != Vector2.zero)
        {
            anim.SetBool("IsWalking", true);
        }
        else if (moveDirection == Vector2.zero && isDashing == false)
        {
            anim.SetBool("IsWalking", false);
        }

    }
    public float GetUpgradeDamage() { 
        return damageupgrade.GetDamage();
    }
    private void Update()
    {
        if (expPickupCollider != null) {
            expPickupCollider.radius = 0.1f + (magnetupgrade.GetMagnetUpgrade() * 0.05f);
            Debug.Log($"TANG INA MO ITO YUNG MAGNET{magnetupgrade.GetMagnetUpgrade()}");
        }

        anim.SetBool("isTakingDamage", healthController.IsTakingDamage());

        if (isDead) return;


        if (healthController._currentHealth <= 0)
        {
            isDead = true;
            anim.SetTrigger("Die");
            anim.SetBool("isTakingDamage", false);
            anim.SetBool("IsWalking", false);
            moveDirection = Vector2.zero;
            dashTimeRemaining = 0f; // Cancel any ongoing dash
        }
        // Handle dash cooldown
        if (dashCooldownRemaining > 0)
        {
            dashCooldownRemaining -= Time.deltaTime;
        }
  

        if (dashCooldownRemaining <= 0 && dashButton != null && !dashButton.interactable)
        {
            dashButton.interactable = true;
        }

        if (timerScript != null && timerText != null)
        {
            // Fetch and display the timer value
            float elapsedTime = timerScript.GetElapsedTime();
            
            int minutes = Mathf.FloorToInt(elapsedTime / 60);
            int seconds = Mathf.FloorToInt(elapsedTime % 60);
            timerText.text = $"{minutes:00}:{seconds:00}";
            
        }

        FlipPlayer();
        moveSpeed =(speedupgrade.GetMs());
        Debug.Log($"ito ang iyong movespeed{moveSpeed}");    
        // Player movement and dashing logic
        if (dashTimeRemaining > 0)
        {
            transform.position += dashDirection * dashSpeed * Time.deltaTime;
            dashTimeRemaining -= Time.deltaTime;

            if (dashTimeRemaining <= 0)
            {
                isDashing = false;
                ghost.isghost = false;
                trail.Delay = 0.05f;
            }
        }
        else
        {
            Vector3 movement = new Vector3(moveDirection.x, moveDirection.y, 0) * moveSpeed * Time.deltaTime;
            transform.position += movement;
        }

        //// Clamp player's position within set boundaries
        //Vector3 clampedPosition = transform.position;
        //clampedPosition.x = Mathf.Clamp(clampedPosition.x, mapMinX, mapMaxX);
        //clampedPosition.y = Mathf.Clamp(clampedPosition.y, mapMinY, mapMaxY);
        //transform.position = clampedPosition;
    }

    private void FlipPlayer()
    {
        // Use the aiming direction if there is one, otherwise use movement direction
        Vector2 effectiveDirection = aimingJoystick.GetDirection().sqrMagnitude > 0 ? aimingJoystick.GetDirection() : moveDirection;

        if (effectiveDirection.x != 0)
        {
            Vector3 playerScale = transform.localScale;
            playerScale.x = Mathf.Sign(effectiveDirection.x) * Mathf.Abs(playerScale.x);
            transform.localScale = playerScale;
        }
    }

    public void Dash()
    {
        if (isDead || dashTimeRemaining > 0 || dashCooldownRemaining > 0) return;
        trail.Delay = 0f;
        anim.SetBool("IsWalking", true);
        dashTimeRemaining = dashDuration;
        dashDirection = moveDirection == Vector2.zero
            ? transform.right * (transform.localScale.x > 0 ? 1 : -1)
            : new Vector3(moveDirection.x, moveDirection.y, 0).normalized;
        ghost.isghost = true;
        isDashing = true;
        dashCooldownRemaining = dashCooldown;

        if (dashButton != null)
        {
            dashButton.interactable = false;
        }
    }



    public void CollectCoin()
    {
        coinsCollected++;
        UpdateCoinText();
    }

    public void CollectGem()
    {
        gemsCollected++;
        UpdateGemText();
    }


    private void UpdateCoinText()
    {
        coinText.text = coinsCollected.ToString();
        coinText1.text = coinsCollected.ToString();
    }

    private void UpdateGemText()
    {
        gemText.text = gemsCollected.ToString();
        gemText1.text = gemsCollected.ToString();
    }

    public void MonsterDefeated()
    {
        monstersDefeated++;
        UpdateMonsterDefeatedText();
    }

    private void UpdateMonsterDefeatedText()
    {
        monsterDefeatedText.text = monstersDefeated.ToString();
    }

    private void UpdateTimerText()
    {
        int minutes = Mathf.FloorToInt(elapsedTime / 60);
        int seconds = Mathf.FloorToInt(elapsedTime % 60);
        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coin"))
        {
            CollectCoin();
            Destroy(other.gameObject);
            AudioManager.Instance.PlaySFX(AudioManager.Instance.itemPickUpSFX);
        }
        else if (other.CompareTag("Gem"))
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.itemPickUpSFX);
            CollectGem();
            Destroy(other.gameObject);
        }
    }

    public void LogElapsedTime()
    {
        if (timerScript != null)
        {
            float elapsedTime = timerScript.GetElapsedTime();
            Debug.Log($"Elapsed Time: {elapsedTime} seconds");
        }
    }

    public int GetGemsCollected() {
        return gemsCollected;
    }

    public int GetCoinsCollected() {
        return coinsCollected;
    }
}