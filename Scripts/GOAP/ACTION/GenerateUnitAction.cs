using UnityEngine;

public class GenerateUnitAction : GOAPAction
{
    private Calculation util;

    void Start()
    {
        actionName = "GenerateUnit";
        cost = 1f;

        preconditions["unitChecked"] = true;
        preconditions["hasSuitableUnit"] = false;

        effects["hasSuitableUnit"] = true;

        util = GetComponent<Calculation>();
    }

    public override bool Execute()
    {
        UnitType best = util.BestUnit;

        UnitManager.Instance.GenerateUnit(best);

        return true;
    }
}
