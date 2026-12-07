using UnityEngine;

public class BossRArm : MonoBehaviour
{
    public BossMain bossMain;

    public Animator animator;
    public CapsuleCollider2D capsuleCollider;
    public GameObject rightDamageDisplay;

    public int damage;
    public Transform attackPoint;
    public float weaponRange;
    public LayerMask playerLayer;

    public int maxHealth;
    public int currentHealth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (currentHealth == 0)
        {
            bossMain.rarmDestroyed = true;
        }
    }
    public void ChangeHealth(int amount)
    {
        if (currentHealth > 0 && amount < 0)
        {
            currentHealth += amount;

            if (amount < 0 && currentHealth > 0)
            {
                //playerMovement.playerHit();
            }
            else if (amount < 0 && currentHealth <= 0)
            {
                //RemovePlayer();
                //RespawnPlayer();
            }
        }
        else if (amount > 0)
        {
            currentHealth += amount;
        }
    }
    public void Attack()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, weaponRange, playerLayer);

        if (hits.Length > 0)
        {
            hits[0].GetComponent<PlayerHealth>().ChangeHealth(-damage);
            Debug.Log("Player hit");
        }
    }
    public void stopRightAttack()
    {
        animator.SetBool("isAttacking", false);
    }

    public void displayRightAttackZone()
    {
        rightDamageDisplay.SetActive(true);
    }
    public void hideRightAttackZone()
    {
        rightDamageDisplay.SetActive(false);
    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(attackPoint.position, weaponRange);
    }
}
