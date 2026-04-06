using UnityEngine;

public class EnemyAnimation : MonoBehaviour
{
    private Animator anim;
    void Awake()
    {
        anim = GetComponent<Animator>();
    }
    public void PlayWalk(bool isWalking)
    {
        anim.SetBool("isWalking", isWalking);
    }
    public void PlayHit()
    {
        anim.SetTrigger("Hit");
    }
    public void PlayGetElectric()
    {
        anim.SetTrigger("Getelectric");
    }
    public void PlayDeath()
    {
        anim.SetTrigger("Dead");
    }
}
