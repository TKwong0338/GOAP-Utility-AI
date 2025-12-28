using UnityEngine;

public class CheckSuitableUnitAction : GOAPAction
{
    private Calculation util;

    void Start()
    {
        actionName = "CheckSuitableUnit";
        cost = 1f;

        util = GetComponent<Calculation>();

        effects["unitChecked"] = true;
    }

    public override bool Execute()
    {
        UnitType best = util.BestUnit;

        bool exists = UnitManager.Instance.DoesUnitExist(best);

        effects["hasSuitableUnit"] = exists;
        effects["unitChecked"] = true;

        return true;
    }
}


