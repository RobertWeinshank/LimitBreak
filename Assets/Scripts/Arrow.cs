using UnityEngine;

public class Arrow : MonoBehaviour
{
    private GameObject target;
    private Rigidbody2D rb;

    public float force;
    public int damage;
    public bool rotateFireball = false;

    private float timer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        //target = GameObject.FindGameObjectWithTag("Player");

       
    }

    // Update is called once per frame
    void Update()
    {
        //rb.AddForce(new Vector3(1f, 0f, 0f));
        timer += Time.deltaTime;
        if (timer > 3.5)
        {
            Destroy(gameObject);
        }
    }

    private void FixedUpdate()
    {
        //rb.AddForce(new Vector3(4f, 0f, 0f), ForceMode2D.Force);
        rb.AddForce(Vector2.left * force, ForceMode2D.Force);
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Dummy"))
        {
            Destroy(gameObject);
        }
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<PlayerHealth>().ChangeHealth(-damage);
            collision.gameObject.GetComponent<PlayerHealth>().ChangeLimit(1);
            Destroy(gameObject);
        }
    }
}
