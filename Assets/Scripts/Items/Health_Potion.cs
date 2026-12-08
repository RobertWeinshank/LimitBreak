using UnityEngine;

public class Health_Potion : MonoBehaviour
{
    public int healthRestore = 3;
    private int healthDifference = 0;
    
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<PlayerHealth>().ChangeHealth(healthRestore);
            Destroy(gameObject);

            if (collision.gameObject.GetComponent<PlayerHealth>().currentHealth > collision.gameObject.GetComponent<PlayerHealth>().maxHealth)
            {
                healthDifference = collision.gameObject.GetComponent<PlayerHealth>().currentHealth - collision.gameObject.GetComponent<PlayerHealth>().maxHealth;
                collision.gameObject.GetComponent<PlayerHealth>().ChangeLimit(-healthDifference);
            }
        }
    }
}
