using UnityEngine;

public class GenerateDefenderAction : GOAPAction
{
    private Calculation util;
    private GenerateDefend GenerateDefend;

    void Start()
    {
        actionName = "GenerateDefender";
        cost = 3f;

        preconditions["baseUnderAttack"] = true;
        preconditions["defenderGenerated"] = false;

        effects["defenderGenerated"] = true;

        util = GetComponent<Calculation>();
        GenerateDefend = GameObject.FindWithTag("Unit Manger").GetComponent<GenerateDefend>();
    }

    public override bool Execute()
    {
        DefenderType bestDefender = util.BestDefendUnit;

        GenerateDefend.GenerateDefender(bestDefender);

        return true;
    }
}
