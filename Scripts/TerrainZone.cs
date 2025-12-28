using System.Collections.Generic;
using UnityEngine;

public class TerrainZone : MonoBehaviour
{
    public TerrainType terrainType;

    private HashSet<GameObject> unitsInside = new HashSet<GameObject>();
    private string troops = "Troops";
    private string armorTeam = "Armor Team";
    private string airForce = "Air Force";
    private string attackPoint = "Attack Point";

    public bool IsBlocked => unitsInside.Count > 0;

    private void Awake()
    {
        var col = GetComponent<Collider>();
        if (col != null) col.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (IsUnit(other))
        {
            unitsInside.Add(other.gameObject);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (IsUnit(other))
        {
            unitsInside.Remove(other.gameObject);
        }
    }

    private bool IsUnit(Collider other)
    {
        return other.CompareTag(troops) ||
               other.CompareTag(armorTeam) ||
               other.CompareTag(airForce) ||
               other.CompareTag(attackPoint);
    }
}
