using UnityEngine;

public class AnimationTrigger : MonoBehaviour
{
    private Animator animator;
    private string isWalk = "isWalking";
    private string isIdle = "isIdle";
    private string isAttack = "isAttack";
    private string isLaunch = "isLaunch";


    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void Animation(int animateState)
    {
        switch (animateState)
        {
            //Idle
            case 0:
                animator.SetBool(isIdle, true);
                animator.SetBool(isWalk, false);
                animator.SetBool(isAttack, false);
                break;
            
            //Walk
            case 1:
                animator.SetBool(isWalk, true);
                animator.SetBool(isIdle, false);
                animator.SetBool(isAttack, false);
                break;

            //Attack
            case 2:
                animator.SetBool(isAttack, true);
                animator.SetBool(isIdle, false);
                animator.SetBool(isWalk, false);
                break;

            //Missile Launch
            case 3:
                animator.SetBool(isLaunch, true);
                break;

            //Missile Attack
            case 4:
                animator.SetBool(isAttack, true);
                break;
        }
    }

    
}
