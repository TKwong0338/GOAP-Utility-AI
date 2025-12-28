using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GOAPPlanner
{
    public List<GOAPAction> GetPlan(
        GOAPState worldState,
        Dictionary<string, bool> goal,
        List<GOAPAction> actions)
    {
        List<GOAPNode> open = new List<GOAPNode>();
        HashSet<GOAPNode> closed = new HashSet<GOAPNode>();

        GOAPNode start = new GOAPNode(null, null, 0, worldState.Clone());
        open.Add(start);

        while (open.Count > 0)
        {
            // Always pick lowest cost node 
            open = open.OrderBy(n => n.cost).ToList();
            GOAPNode current = open[0];

            // SUCCESS: goal reached
            if (current.state.MeetsGoal(goal))
                return ExtractPlan(current);

            open.Remove(current);
            closed.Add(current);

            foreach (var action in actions)
            {
                if (!action.ArePreconditionsMet(current.state))
                    continue;

                GOAPState newState = current.state.Clone();
                newState.ApplyEffects(action.effects);

                GOAPNode newNode = new GOAPNode(
                    current,
                    action,
                    current.cost + action.cost,
                    newState
                );

                if (closed.Any(n => StatesEqual(n.state, newState)))
                    continue;

                open.Add(newNode);
            }
        }

        return null; // no plan found
    }

    private List<GOAPAction> ExtractPlan(GOAPNode node)
    {
        List<GOAPAction> plan = new List<GOAPAction>();
        while (node.action != null)
        {
            plan.Insert(0, node.action);
            node = node.parent;
        }
        return plan;
    }

    private bool StatesEqual(GOAPState a, GOAPState b)
    {
        if (a.Count != b.Count) return false;
        foreach (var kvp in a)
        {
            if (!b.ContainsKey(kvp.Key) || b[kvp.Key] != kvp.Value)
                return false;
        }
        return true;
    }
}
