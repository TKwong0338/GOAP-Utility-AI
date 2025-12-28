using UnityEngine;

public class DefendBase : MonoBehaviour
{
    private GameObject targets1;
    private GameObject targets2;
    private GameObject targets3;

    private AIUnit targetCode1;
    private AIUnit targetCode2;
    private AIUnit targetCode3;

    private AnimationTrigger trigger;

    public DefenderType defenderType;
    private float dmg = 100f;

    private bool isReach = false;

    private Vector3 targetPos1;
    private Vector3 targetPos2;
    private Vector3 targetPos3;

    private float stopDistance = 3f;

    private bool isDied = false;

    void Start()
    {
        trigger = GetComponent<AnimationTrigger>();

        targets1 = GameObject.FindGameObjectWithTag("counter1");
        targets2 = GameObject.FindGameObjectWithTag("counter2");
        targets3 = GameObject.FindGameObjectWithTag("counter3");

        if (targets1 != null)
        {
            targetCode1 = targets1.GetComponent<AIUnit>();
            targetCode1.SetDefenderSwapn(true);
            targetPos1 = targets1.transform.position;
        }
        if (targets2 != null)
        {
            targetCode2 = targets2.GetComponent<AIUnit>();
            targetCode2.SetDefenderSwapn(true);
            targetPos2 = targets2.transform.position;
        }
        if (targets3 != null)
        {
            targetCode3 = targets3.GetComponent<AIUnit>();
            targetCode3.SetDefenderSwapn(true);
            targetPos3 = targets3.transform.position;
        }

        if (targets1 == null && targets2 == null && targets3 == null)
        {
            Destroy(gameObject);
        }

    }

    void Update()
    {
        if (CheckTarget(targets1, targets2, targets3))
        {
            SetDamage();
            if (!isReach)
            {
                MoveToDefend();
            }
            else if (isReach)
            {
                trigger.Animation(2);
            }
        }

        if (isDied)
        {
            Destroy(gameObject);
        }
        
    }

    public void MoveToDefend()
    {
        trigger.Animation(1);

        if (targetPos1 != Vector3.zero)
        {
            MoveToTarget(targetPos1);
        }
        else if (targetPos2 != Vector3.zero)
        {
            MoveToTarget(targetPos2);
        }
        else if (targetPos3 != Vector3.zero)
        {
            MoveToTarget(targetPos3);
        }
    }
    private void MoveToTarget(Vector3 targetPos)
    {
        Vector3 direction = targetPos - transform.position;
        direction.y = 0;

        // Rotate the unit to face the base (only around the Y-axis)
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);

        // Move the unit towards the base
        transform.position = Vector3.MoveTowards(transform.position, targetPos, Time.deltaTime * 2f);

        // Check if the unit is within the stop distance
        if (Vector3.Distance(transform.position, targetPos) <= stopDistance)
        {
            isReach = true;
        }
    }
    private bool CheckTarget(GameObject target1, GameObject target2, GameObject target3)
    {
        return target1 != null || target2 != null || target3 != null;
    }
    public void SetDamage()
    {
        if (targetCode1 != null)
        {
            targetCode1.TakeDmgBasedType(defenderType, dmg);
        }
        if (targetCode2 != null)
        {
            targetCode2.TakeDmgBasedType(defenderType, dmg);
        }
        if (targetCode3 != null)
        {
            targetCode3.TakeDmgBasedType(defenderType, dmg);
        }
    }
    public void RemoveTarget(AIUnit target)
    {
        if (target == targetCode1)
        {
            targetCode1 = null;
        }
        else if (target == targetCode2)
        {
            targetCode2 = null;
        }
        else if (target == targetCode3)
        {
            targetCode3 = null;
        }
    }
    public void SetDefenderDied()
    {
        this.isDied = true;
    }
}
