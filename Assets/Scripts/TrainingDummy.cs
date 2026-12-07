using UnityEngine;

public class TrainingDummy : MonoBehaviour
{
    public Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void DummyHit()
    {
        animator.SetBool("isHurt", true);
    }
    public void EndHit()
    {
        animator.SetBool("isHurt", false);
    }
}
