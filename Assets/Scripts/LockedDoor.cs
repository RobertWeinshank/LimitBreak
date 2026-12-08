using UnityEngine;

public class LockedDoor : MonoBehaviour
{
    public GameObject doorBarrier;
    public GameObject[] enemies;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (AllEnemiesDefeated())
        {
            //doorAnimation.SetBool("isOpened", true);

            doorBarrier.SetActive(false);
        }
    }

    bool AllEnemiesDefeated()
    {
        foreach (GameObject enemy in enemies)
        {
            if (enemy != null)
            {
                return false;
            }
        }
        return true;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            doorBarrier.SetActive(true);
        }
    }
}
