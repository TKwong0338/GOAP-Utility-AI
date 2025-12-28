using UnityEngine;

public class MoveUnit : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float attackStoppingDistance = 5f;
    public bool gotTarget = false;

    private Transform targetPoint;
    private bool isAttackTarget = false;

    private AnimationTrigger animationTrigger;
    private UnitAttack unitAttack;

    public bool ReachedAttackPoint = false;

    private void Start()
    {
        unitAttack = GetComponent<UnitAttack>();
        animationTrigger = GetComponent<AnimationTrigger>();

    }

    public void SetTarget(Transform point)
    {
        targetPoint = point;
        isAttackTarget = point.CompareTag("Attack Point");
        gotTarget = true;

        if (isAttackTarget && unitAttack != null)
        {
            // Assign target directly to UnitAttack
            APManager ap = point.GetComponent<APManager>();
            if (ap != null)
                unitAttack.currentTarget = ap;
        }
    }

    private void Update()
    {
        if (targetPoint == null) return;

        Vector3 direction = targetPoint.position - transform.position;

        // Stop at attack distance
        float stopDistance = isAttackTarget ? attackStoppingDistance : 0.1f;

        if (direction.magnitude > stopDistance)
        {

            // Rotate only on Y axis
            Vector3 flatDir = new Vector3(direction.x, 0, direction.z);

            if (flatDir.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(flatDir);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
            }


            // Move forward
            Vector3 newPos = Vector3.MoveTowards(transform.position, targetPoint.position, moveSpeed * Time.deltaTime);
            newPos.y = transform.position.y; 
            transform.position = newPos;

            // Walk animation
            animationTrigger.Animation(1);
        }
        else
        {
            // When reached attack point
            if (isAttackTarget)
            {
                ReachedAttackPoint = true;
            }

            animationTrigger.Animation(0);
            gotTarget = false;
        }

    }
}
