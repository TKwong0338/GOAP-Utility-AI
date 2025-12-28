using System.Collections.Generic;

public class GOAPState : Dictionary<string, bool>
{
    public GOAPState Clone()
    {
        GOAPState newState = new GOAPState();
        foreach (var kvp in this)
            newState[kvp.Key] = kvp.Value;
        return newState;
    }

    public void ApplyEffects(Dictionary<string, bool> effects)
    {
        foreach (var eff in effects)
            this[eff.Key] = eff.Value;
    }

    public bool MeetsGoal(Dictionary<string, bool> goal)
    {
        foreach (var g in goal)
        {
            if (!ContainsKey(g.Key) || this[g.Key] != g.Value)
                return false;
        }
        return true;
    }
}
