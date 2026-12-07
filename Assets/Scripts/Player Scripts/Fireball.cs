using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Fireball : MonoBehaviour
{
    private Rigidbody2D rb;

    private bool lookingLeft = false;

    public int damage = 1;
    private float timer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer > 3.5f)
        {
            Destroy(gameObject);
        }
    }
    
    public void Setup(Vector2 direction, float force)
    {
        rb = GetComponent<Rigidbody2D>();
        //rb.AddForce(direction * force, ForceMode2D.Impulse);

        if (lookingLeft)
        {
            rb.AddForce(direction * force, ForceMode2D.Impulse);
        }
        else
        {
            rb.AddForce(-direction * force, ForceMode2D.Impulse);
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.CompareTag("Boundry"))
        {
            Destroy(gameObject);
        }
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Destroy(gameObject);
            collision.gameObject.GetComponent<EnemyHealth>().ChangeHealth(-damage);
        }
        if (collision.gameObject.CompareTag("Slime"))
        {
            Destroy(gameObject);
            collision.gameObject.GetComponent<SlimeHealth>().ChangeHealth(-damage);
        }
        if (collision.gameObject.CompareTag("MediumSlime"))
        {
            Destroy(gameObject);
            collision.gameObject.GetComponent<MediumSlimeHealth>().ChangeHealth(-damage);
        }
        if (collision.gameObject.CompareTag("SmallSlime"))
        {
            Destroy(gameObject);
            collision.gameObject.GetComponent<SmallSlimeHealth>().ChangeHealth(-damage);
        }
        if (collision.gameObject.CompareTag("BossHead"))
        {
            Destroy(gameObject);
            collision.gameObject.GetComponent<BossHead>().ChangeHealth(-damage);
        }
        
        if (collision.gameObject.CompareTag("BossBody"))
        {
            Destroy(gameObject);
            collision.gameObject.GetComponent<BossBody>().ChangeHealth(-damage);
        }
        
        if (collision.gameObject.CompareTag("BossRArm"))
        {
            Destroy(gameObject);
            collision.gameObject.GetComponent<BossRArm>().ChangeHealth(-damage);
        }
        
        if (collision.gameObject.CompareTag("BossLArm"))
        {
            Destroy(gameObject);
            collision.gameObject.GetComponent<BossLArm>().ChangeHealth(-damage);
        }
        
        if (collision.gameObject.CompareTag("BossShoulder"))
        {
            Destroy(gameObject);
            collision.gameObject.GetComponent<BossShoulder>().ChangeHealth(-damage);
        }
        if (collision.gameObject.CompareTag("Dummy"))
        {
            Destroy(gameObject);
            collision.gameObject.GetComponent<TrainingDummy>().DummyHit();
        }
        if (collision.gameObject.CompareTag("Demoness"))
        {
            Destroy(gameObject);
            collision.gameObject.GetComponent<DemonessHealth>().ChangeHealth(-damage);
        }
    }
}
