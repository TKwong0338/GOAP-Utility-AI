using UnityEngine;

public class AIUnit : MonoBehaviour
{
    private float unitHP;
    private float unitDMG;
    private float dmgTake = 0f;
    public AIunitType type;

    private GameObject targetBase;
    private Vector3 targetBasePosition;
    private Base BaseCode;

    private GameObject defender;
    private DefendBase DefendBase;

    private bool isReach = false;
    private bool isDied = false;
    private float stopDistance = 5f;

    private bool isDefendSwapn = false;
    private bool isUnderAttack;

    private AnimationTrigger trigger;

    void Start()
    {
        targetBase = GameObject.FindGameObjectWithTag("Base");
        targetBasePosition = targetBase.transform.position;
        BaseCode = targetBase.GetComponent<Base>();
        trigger = GetComponent<AnimationTrigger>();
        CheckType();
        isUnderAttack = false;
        isDied = false;

        InvokeRepeating("DmgTake", 0f, 1f);
    }

    private void Update()
    {
        if (isDefendSwapn)
        {
            defender = GameObject.FindGameObjectWithTag("Defender");
            if (defender != null) 
            {
                DefendBase = defender.GetComponent<DefendBase>();
            }
        }

        if (!isReach)
        {
            MoveToBase();
        }
        else if (isReach && !isDied)
        {
            trigger.Animation(2);
        }
        else if (isDied)
        {
            if (DefendBase != null)
            {
                DefendBase.SetDefenderDied();
                DefendBase.RemoveTarget(this);  
            }
            Destroy(gameObject);  
        }
    }

    public float GetUnitDamage()
    {
        return unitDMG;
    }

    private void CheckType()
    {
        switch (type)
        {
            case AIunitType.C1:
                unitHP = 100f;
                unitDMG = 10f;
                break;

            case AIunitType.C2:
                unitHP = 400f;
                unitDMG = 40f;
                break;

            case AIunitType.C3:
                unitHP = 200f;
                unitDMG = 60f;
                break;
        }
    }

    public AIunitType GetAIUnitType()
    {
        return type;
    }

    public void MoveToBase()
    {
        trigger.Animation(1);
        Vector3 direction = targetBasePosition - transform.position;
        direction.y = 0;

        // Rotate the unit to face the base (only around the Y-axis)
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);

        // Move the unit towards the base
        transform.position = Vector3.MoveTowards(transform.position, targetBasePosition, Time.deltaTime * 2f);

        // Check if the unit is within the stop distance
        if (Vector3.Distance(transform.position, targetBasePosition) <= stopDistance)
        {
            isReach = true;
        }
    }

    public void TakeDmgBasedType(DefenderType dType, float dmg)
    {
        switch (type)
        {
            case AIunitType.C1:
                if (dType == DefenderType.D1) this.dmgTake = dmg;
                else if (dType == DefenderType.D2) this.dmgTake = dmg * 1.5f;
                else if (dType == DefenderType.D3) this.dmgTake = dmg * 0.5f;
                break;

            case AIunitType.C2:
                if (dType == DefenderType.D1) this.dmgTake = dmg * 0.5f;
                else if (dType == DefenderType.D2) this.dmgTake = dmg;
                else if (dType == DefenderType.D3) this.dmgTake = dmg * 1.5f;
                break;

            case AIunitType.C3:
                if (dType == DefenderType.D1) this.dmgTake = dmg * 1.5f;
                else if (dType == DefenderType.D2) this.dmgTake = dmg * 0.5f;
                else if (dType == DefenderType.D3) this.dmgTake = dmg;
                break;
        }
    }

    public void DmgTake()
    {
        if (unitHP <= 0)
        {
            isDied = true; // Mark unit as dead before destroying it
        }
        else if (unitHP > 0)
        {
            unitHP -= dmgTake;
        }
        dmgTake = 0;
    }

    public void SetDefenderSwapn(bool swap)
    {
        this.isDefendSwapn = swap;
    }

    public bool GetIsDied()
    {
        return isDied;
    }
}
