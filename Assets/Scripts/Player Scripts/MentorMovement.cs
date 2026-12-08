using UnityEngine;
using UnityEngine.EventSystems;

public class MentorMovement : MonoBehaviour
{
    [SerializeField] private Animator animator;
    private Vector2 input;
    private Rigidbody2D rb;
    public float speed = 10.0f;
    public Transform lookDirection;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator.SetBool("isIdle", true);
    }

    // Update is called once per frame
    void Update()
    {
        input.x = Input.GetAxisRaw("Horizontal");
        input.y = Input.GetAxisRaw("Vertical");

        input.Normalize();

        

        if (Input.GetKeyDown(KeyCode.D))
        {
            GetComponent<SpriteRenderer>().flipX = false;
            //GetComponent<SpriteRenderer>().flipX = false;
            //animator.SetBool("isWalking", true);
            //animator.SetBool("isIdle", false);
        }
        else if (Input.GetKeyDown(KeyCode.A))
        {
            GetComponent<SpriteRenderer>().flipX = true;
            //animator.SetBool("isWalking", true);
            //animator.SetBool("isIdle", false);
        }
        else if (rb.linearVelocity.x == 0 && rb.linearVelocity.y == 0)
        {
            animator.SetBool("isWalking", false);
            animator.SetBool("isIdle", true);
        }

        if (input.x != 0 || input.y != 0)
        {
            animator.SetBool("isIdle", false);
            animator.SetBool("isWalking", true);

            //if (mouseDirection.x > input.x )
            //{
            //    GetComponent<SpriteRenderer>().flipX = false;
            //    //transform.localScale = new Vector3(1, 1, 1);
            //    lookingLeft = false;
            //}
            //else if (mouseDirection.x < input.x)
            //{
            //    GetComponent<SpriteRenderer>().flipX = true;
            //    //transform.localScale = new Vector3(-1, 1, 1);
            //    lookingLeft = true;
            //}
        }
        
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = input * speed;
    }
}
