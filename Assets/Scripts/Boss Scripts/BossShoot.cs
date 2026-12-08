using UnityEngine;

public class BossShoot : MonoBehaviour
{
    public BossMain bossMain;

    public GameObject magic;
    public Transform magicPos;
    public AudioSource shootClip;

    private float timer;

    private GameObject player;
    public bool shootAttack = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        if (shootAttack)
        {
            if (player != null && !bossMain.bodyDestroyed)
            {
                float distance = Vector2.Distance(transform.position, player.transform.position);
                timer += Time.deltaTime;
                if (timer > 2)
                {
                    timer = 0;
                    shoot();
                }
            }
        }       
        //Debug.Log(distance);
    }

    public void shoot()
    {
        Instantiate(magic, magicPos.position, Quaternion.identity);
        shootClip.Play();
    }
}
