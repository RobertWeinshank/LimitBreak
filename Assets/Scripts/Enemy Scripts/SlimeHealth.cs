using UnityEngine;

public class SlimeHealth : MonoBehaviour
{
    [SerializeField] Floating_Healthbar floatingHealthBar;
    public EnemyMovement enemyMovement;
    private Rigidbody2D rb;
    private Transform currentPoint;

    public GameObject mediumSlime;

    public float currentHealth;
    public float maxHealth;

    Vector2 futurePosition;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        floatingHealthBar = GetComponentInChildren<Floating_Healthbar>();
    }

    void Start()
    {
        floatingHealthBar.UpdateHealthBar(currentHealth, maxHealth);
    }
    private void Update()
    {
        futurePosition = new Vector2(transform.position.x + .1f, transform.position.y + .1f);
        if (currentHealth <= (maxHealth / 2))
        {
            Instantiate(mediumSlime, gameObject.transform.position, Quaternion.identity);
            Instantiate(mediumSlime, futurePosition, Quaternion.identity);
            enemyMovement.enemyKilled();
        }
    }
    public void ChangeHealth(int amount)
    {
        currentHealth += amount;
        floatingHealthBar.UpdateHealthBar(currentHealth, maxHealth);

        if (amount < 0 && currentHealth > 0)
        {
            //enemyMovement.enemyHit();
        }

        if (currentHealth <= 0)
        {
            enemyMovement.enemyKilled();
        }
    }
}
