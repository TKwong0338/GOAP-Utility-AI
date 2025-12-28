using UnityEngine;

public class GenerateDefend : MonoBehaviour
{
    public GameObject D1Prefabs;
    public GameObject D2Prefabs;
    public GameObject D3Prefabs;
    private Transform baseTransform;

    private GameObject GetPrefab(DefenderType type)
    {
        return type switch
        {
            DefenderType.D1 => D1Prefabs,
            DefenderType.D2 => D2Prefabs,
            DefenderType.D3 => D3Prefabs,
            _ => null
        };
    }

    public void GenerateDefender(DefenderType type)
    {
        baseTransform = GameObject.FindWithTag("Base").transform;
        GameObject prefabs = GetPrefab(type);
        if (prefabs != null)
        {
            GameObject newDefender = Instantiate(prefabs, baseTransform.position, baseTransform.rotation);
        }

    }
}
