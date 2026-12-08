using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public PlayerMovement playerMovement;
    public Limit_Display_Bar limitBar;
    public Floating_Healthbar healthbar;
    
    public int currentHealth;
    public int maxHealth;

    public int currentLimit;
    public int maxLimit;

    public TMP_Text HealthText;
    public TMP_Text LimitText;

    public SpriteRenderer iceLimit;

    public int healthDifference;
    private int limitDifference;

    private float timer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        HealthText.text = "HP: " + currentHealth + " / " + maxHealth;
        LimitText.text = "Limit Point: " + currentLimit + " / " + maxLimit;
        
        //limitBar = GetComponentInChildren<Limit_Display_Bar>();
        //healthbar = GetComponentInChildren<Floating_Healthbar>();
    }

    private void Update()
    {
        //limitBar.UpdateLimitBar(currentLimit, maxLimit);
        //healthbar.UpdateHealthBar(currentHealth, maxHealth);

        if (currentLimit > 0)
        {
            timer += Time.deltaTime;
            if (timer > 2)
            {
                timer = 0;
                ChangeLimit(-1);
            }
        }

        if (currentHealth > maxHealth)
        {
            healthDifference = currentHealth - maxHealth;
            ChangeHealth(-healthDifference);
        }
        if (currentLimit < 0)
        {
            limitDifference = 0 - currentLimit;
            ChangeLimit(limitDifference);
        }

        if (currentLimit < (maxLimit / 4))
        {
            iceLimit.color = new Color(1, 1, 1, 0);
        }
        else if (currentLimit >= (maxLimit / 4) && currentLimit < (maxLimit / 3.4))
        {
            iceLimit.color = new Color(1, 1, 1, .14f);
        }
        else if (currentLimit >= (maxLimit / 3.4) && currentLimit < (maxLimit / 1.8))
        {
            iceLimit.color = new Color(1, 1, 1, .3f);
        }
        else if (currentLimit >= (maxLimit / 1.8) && currentLimit <= (maxLimit / 1.5))
        {
            iceLimit.color = new Color(1, 1, 1, .4f);
        }
        else if (currentLimit >= (maxLimit / 1.3) && currentLimit <= (maxLimit / 1.1))
        {
            iceLimit.color = new Color(1, 1, 1, .65f);
        }
        else if (currentLimit >= (maxLimit / 1.1))
        {
            iceLimit.color = new Color(1, 1, 1, .8f);
        }

    }

    public void ChangeHealth(int amount)
    {
        if (currentHealth > 0 && amount < 0)
        {
            currentHealth += amount;
            HealthText.text = "HP: " + currentHealth + " / " + maxHealth;
            healthbar.UpdateHealthBar(currentHealth, maxHealth);

            if (amount < 0 && currentHealth > 0)
            {
                //playerMovement.playerHit();
            }
            else if (amount < 0 && currentHealth <= 0)
            {
                //playerMovement.playerDied();
                RemovePlayer();
                RespawnPlayer();
            }
        }
        else if (amount > 0)
        {
            currentHealth += amount;
            HealthText.text = "HP: " + currentHealth + " / " + maxHealth;
        }
    }

    public void ChangeLimit(int amount)
    {
        currentLimit += amount;
        LimitText.text = "Limit Point: " + currentLimit + " / " + maxLimit;
        limitBar.UpdateLimitBar(currentLimit, maxLimit);

        if (currentLimit == maxLimit)
        {
            RemovePlayer();
            RespawnPlayer();
        }
    }

    public void RemovePlayer()
    {
        Destroy(gameObject);
    }

    public void RespawnPlayer()
    {
        //fadeAnim.Play("FadeToWhite");
        //StartCoroutine(DelayFade());
        SceneManager.LoadScene("Respawn");
        //StartCoroutine(DelayFade());
        ChangeHealth(maxHealth);
        ChangeLimit(maxLimit);
    }
}
