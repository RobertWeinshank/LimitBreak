using UnityEngine;
using UnityEngine.SceneManagement;

public class WinScript : MonoBehaviour
{
    public BossMain boss;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (boss.bossDestroyed)
        {
            Debug.Log("Boob");
            if (collision.gameObject.CompareTag("Player"))
            {
                Debug.Log("Butt");
                SceneManager.LoadScene("VictoryScene");
            }
        }      
    }
}
