using UnityEngine;

public class Limit_Potion : MonoBehaviour
{
    public int limitRestore = 3;
    private int limitDifference = 0;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<PlayerHealth>().ChangeLimit(-limitRestore);
            Destroy(gameObject);

            if (collision.gameObject.GetComponent<PlayerHealth>().currentLimit > collision.gameObject.GetComponent<PlayerHealth>().maxLimit)
            {
                limitDifference = collision.gameObject.GetComponent<PlayerHealth>().currentLimit - collision.gameObject.GetComponent<PlayerHealth>().maxLimit;
                collision.gameObject.GetComponent<PlayerHealth>().ChangeLimit(limitDifference);
            }
        }
    }
}
