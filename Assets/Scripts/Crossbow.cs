using UnityEngine;

public class Crossbow : MonoBehaviour
{
    public GameObject rightArrow;
    public GameObject leftArrow;
    public bool shootLeft;

    public Transform crossbowPos;
    private float timer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer > 2)
        {
            if (shootLeft)
            {
                leftShoot();
                timer = 0;
            }
            else
            {
                rightShoot();
                timer = 0;
            }
        }
    }

    public void leftShoot()
    {
        Instantiate(leftArrow, crossbowPos.position, Quaternion.identity);
    }
    public void rightShoot()
    {
        Instantiate(rightArrow, crossbowPos.position, Quaternion.identity);
    }
}
