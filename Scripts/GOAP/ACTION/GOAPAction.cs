using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class GOAPAction : MonoBehaviour
{
    public string actionName;
    public float cost = 1f;

    public Dictionary<string, bool> preconditions = new Dictionary<string, bool>();
    public Dictionary<string, bool> effects = new Dictionary<string, bool>();

    public bool ArePreconditionsMet(GOAPState state)
    {
        foreach (var pre in preconditions)
        {
            if (!state.ContainsKey(pre.Key) || state[pre.Key] != pre.Value)
                return false;
        }
        return true;
    }

    public abstract bool Execute();
}

