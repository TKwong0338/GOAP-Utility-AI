using UnityEngine;

public class SendUnitToAttackAction : GOAPAction
{
    private Calculation util;

    void Start()
    {
        actionName = "SendUnitToAttack";
        cost = 2f;

        preconditions["hasSuitableUnit"] = true;

        effects["attackPointDestroyed"] = true;

        util = GetComponent<Calculation>();
    }

    public override bool Execute()
    {

        UnitType best = util.BestUnit;
        Transform targetPoint = util.CurrentAttackPoint;

        // Missile system
        if (best == UnitType.Missile)
        {
            GameObject missile = UnitManager.Instance.GetExistingUnit(best);


            MissileAttack missileAttack = missile.GetComponent<MissileAttack>();


            missileAttack.SetTarget(targetPoint);

            return true;
        }
        else
        {
            // Ground / air units that use MoveUnit + UnitAttack
            GameObject unit = UnitManager.Instance.GetExistingUnit(best);
            MoveUnit mover = unit.GetComponent<MoveUnit>();

            mover.SetTarget(targetPoint);   
            return true;
        }
    }
}
