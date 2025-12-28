using System.Collections.Generic;
using UnityEngine;

public class GOAPAgent : MonoBehaviour
{
    public List<GOAPAction> actions = new List<GOAPAction>();
    public Dictionary<string, bool> worldState = new Dictionary<string, bool>();
    public Dictionary<string, bool> goal = new Dictionary<string, bool>();

    private GOAPPlanner planner = new GOAPPlanner();
    private Queue<GOAPAction> plan;

    void Start()
    {
        // ATTACK states
        worldState["unitChecked"] = false;
        worldState["hasSuitableUnit"] = false;
        worldState["attackPointDestroyed"] = false;

        // DEFEND states
        worldState["baseUnderAttack"] = false;
        worldState["defenderGenerated"] = false;

        // Default goal
        goal["attackPointDestroyed"] = true;

        actions.Clear();
        GOAPAction[] components = GetComponents<GOAPAction>();
        actions.AddRange(components);

    }
    public void StartDefendPlan()
    {
        // Clear previous goals 
        goal.Clear();
        worldState["attackPointDestroyed"] = false; 
        worldState["defenderGenerated"] = false; 
        goal["defenderGenerated"] = true; 

        worldState["baseUnderAttack"] = true; 

        plan = null;
        BuildPlan();
    }

    public void StartAttackPlan()
    {
        // Clear previous goals 
        goal.Clear();
        worldState["unitChecked"] = false;
        worldState["hasSuitableUnit"] = false;
        worldState["defenderGenerated"] = false;
        worldState["baseUnderAttack"] = false; 

        goal["attackPointDestroyed"] = true; 

        plan = null;
        BuildPlan();
    }

    void Update()
    {
        if (plan == null || plan.Count == 0) return;

        GOAPAction current = plan.Peek();

        bool done = current.Execute();

        if (done)
        {
            // Apply its effects to world state
            foreach (var eff in current.effects)
                worldState[eff.Key] = eff.Value;

            plan.Dequeue();
        }
    }

    public void BuildPlan()
    {
        var state = new GOAPState();
        foreach (var kvp in worldState)
            state[kvp.Key] = kvp.Value;

        List<GOAPAction> path = planner.GetPlan(state, goal, actions);

        plan = new Queue<GOAPAction>(path);

    }
}
