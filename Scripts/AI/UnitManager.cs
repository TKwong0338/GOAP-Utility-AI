using UnityEngine;
using System.Collections.Generic;

public class UnitManager : MonoBehaviour
{
    public static UnitManager Instance;

    public GameObject troopsPrefab;
    public GameObject armorTeamPrefab;
    public GameObject airForcePrefab;
    public GameObject missilePrefab;

    private List<GameObject> spawnedUnits = new List<GameObject>();

    void Awake()
    {
        Instance = this;
    }

    // Convert UnitType → prefab
    private GameObject GetPrefab(UnitType type)
    {
        return type switch
        {
            UnitType.Troops => troopsPrefab,
            UnitType.ArmorTeam => armorTeamPrefab,
            UnitType.AirForce => airForcePrefab,
            UnitType.Missile => missilePrefab,
            _ => null
        };
    }

    // ===== Generate unit on a Territory object =====
    public GameObject GenerateUnit(UnitType type)
    {
        GameObject prefab = GetPrefab(type);

        GameObject[] territories = GameObject.FindGameObjectsWithTag("Territory");


        // Take first territory (or choose nearest later)
        Transform spawnPoint = territories[0].transform;

        GameObject newUnit = Instantiate(prefab, spawnPoint.position, spawnPoint.rotation);
        spawnedUnits.Add(newUnit);


        return newUnit;
    }

    // GOAP check: does a unit exist?
    public bool DoesUnitExist(UnitType type)
    {
        foreach (var u in spawnedUnits)
        {
            if (u == null) continue;

            UnitInfo info = u.GetComponent<UnitInfo>();
            if (info != null && info.unitType == type)
                return true;
        }
        return false;
    }
    public GameObject GetExistingUnit(UnitType type)
    {
        foreach (var u in spawnedUnits)
        {
            if (u == null) continue;

            UnitInfo info = u.GetComponent<UnitInfo>();
            if (info != null && info.unitType == type)
                return u;
        }
        return null;
    }

}
