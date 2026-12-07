using UnityEngine;

public class DemonessMovement : MonoBehaviour
{
    public Transform detectionPoint;
    public LayerMask playerLayer;

    public float speed;
    public float playerDetectRange = 2;
    public float attackCooldown = 2;
    public float attackRange = 0.2f;
    Vector2 direction;

    private float attackCooldownTimer;
    public float moveCooldownTimer = 2;
    private int facingDirection = -1;

    public Animator animator;
    private Rigidbody2D rb;
    private Transform player;

    public float enemyHeight;
    public bool inChase = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        CheckForPlayer();
        moveCooldownTimer += Time.deltaTime;

        if (attackCooldownTimer > 0)
        {
            attackCooldownTimer -= Time.deltaTime;
        }

        if (inChase)
        {
            if (moveCooldownTimer >= 2)
            {
                Debug.Log("teleport");
                Chase();
                moveCooldownTimer = 0;
            }
            //Chase();
        }

        //sets velocity to 0 when attacking; dont need to have this, kinda like the enemies being able to move while shooting at the player
        //else if (enemyState == EnemyState.Attacking)
        //{
        //    rb.linearVelocity = Vector2.zero;
        //}
    }

    void Chase()
    {
        if (player.position.x > transform.position.x && facingDirection == -1 ||
            player.position.x < transform.position.x && facingDirection == 1)
        {
            Flip();
        }

        //Vector2 direction = (player.position - transform.position).normalized;
        rb.position += direction * (speed);
        //rb.linearVelocity = direction * speed;
    }

    void Flip()
    {
        facingDirection *= -1;
        transform.localScale = new Vector3(transform.localScale.x * -1, enemyHeight, 1);
    }
    private void CheckForPlayer()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(detectionPoint.position, playerDetectRange, playerLayer);
        //Debug.Log("Checking for player");
        if (hits.Length > 0)
        {
            player = hits[0].transform;
            direction = (player.position - transform.position).normalized;
            //Debug.Log("Detected Plyaer");

            if (Vector2.Distance(transform.position, player.position) <= attackRange && attackCooldownTimer <= 0)
            {
                attackCooldownTimer = attackCooldown;
                if (player.position.x > transform.position.x && facingDirection == -1 || player.position.x < transform.position.x && facingDirection == 1)
                {
                    Flip();
                }
                //ChangeState(EnemyState.Attacking);
                animator.SetBool("isIdle", false);
                animator.SetBool("isAttacking", true);

                Debug.Log("Attack");
            }

            else if (Vector2.Distance(transform.position, player.position) >= attackRange)
            {
                //ChangeState(EnemyState.Chasing);
                inChase = true;
            }
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
            animator.SetBool("isIdle", true);
            inChase = false;
        }
    }

    public void turnAttackOff()
    {
        animator.SetBool("isAttacking", false);
        animator.SetBool("isIdle", true);
    }

    public void enemyKilled()
    {
        Destroy(gameObject);
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(detectionPoint.position, playerDetectRange);
    }
}
