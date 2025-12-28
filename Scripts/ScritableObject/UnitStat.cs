using UnityEngine;

[CreateAssetMenu(fileName = "UnitStat", menuName = "Scriptable Objects/UnitStat.asset")]
public class UnitStat : ScriptableObject
{
    public float troopsHP = 100f;
    public float troopsDMG = 10f;
    public float troopsAttackSpeed = 1f;

    public float armorTeamHP = 400f;
    public float armorTeamDMG = 40f;
    public float armorTeamAttackSpeed = 2.5f;

    public float airForceHP = 200f;
    public float airForceDMG = 60f;
    public float airForceAttackSpeed = 0.5f;

}
