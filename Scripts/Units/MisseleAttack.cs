using UnityEngine;
using System.Collections;

public class MissileAttack : MonoBehaviour
{
    public UnitStat unitStat;
    public UnitType unitType;

    public float launchAnimTime = 2f;
    public float attackAnimTime = 2f;

    private AnimationTrigger animationTrigger;

    private Transform targetPoint;
    private APManager targetAP;

    private bool hasTarget = false;
    private bool isAttacking = false;

    private void Start()
    {
        animationTrigger = GetComponent<AnimationTrigger>();
    }

    // Set the target attack point
    public void SetTarget(Transform target)
    {
        if (target == null) return;

        targetPoint = target;
        targetAP = target.GetComponent<APManager>();
        hasTarget = targetAP != null;
    }

    private void Update()
    {
        if (hasTarget && !isAttacking)
        {
            StartCoroutine(MissileRoutine());
        }
    }

    private IEnumerator MissileRoutine()
    {
        isAttacking = true;

        // 1. Launch animation
        animationTrigger.Animation(3);
        yield return new WaitForSeconds(launchAnimTime);

        // 2. Instantly move to the target point
        if (targetPoint != null)
            transform.position = targetPoint.position;

        // 3. Attack animation
        animationTrigger.Animation(4);
        yield return new WaitForSeconds(attackAnimTime);

        if (targetAP != null)
        {
            targetAP.MissileAttack(); 
        }
        Destroy(gameObject);
    }
}
