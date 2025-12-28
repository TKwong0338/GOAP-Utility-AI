using UnityEngine;
using System.Collections;

public class UnitAttack : MonoBehaviour
{

    [Header("Unit Stats")]
    public UnitStat unitStat;
    public UnitType unitType;

    public MoveUnit moveUnit;

    private AnimationTrigger animationTrigger;

    [HideInInspector] public APManager currentTarget;
    [HideInInspector] public bool isAttacking = false;

    private void Start()
    {
        animationTrigger = GetComponent<AnimationTrigger>();
        moveUnit = GetComponent<MoveUnit>();
    }
    private void Update()
    {
        if (currentTarget != null && !isAttacking && moveUnit.ReachedAttackPoint)
        {
            StartCoroutine(AttackRoutine());
        }

    }

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;

        while (currentTarget != null && !currentTarget.GetIsDead())
        {
            // Play attack animation
            animationTrigger.Animation(2);

            // Then apply damage
            float dmg = GetDamageByUnitType();
            currentTarget.TakeDamage(dmg);

            // Wait for attack speed
            yield return new WaitForSeconds(GetAttackInterval());
        }

        // Cleanup
        isAttacking = false;
        animationTrigger.Animation(0);
    }


    private float GetDamageByUnitType()
    {
        switch (unitType)
        {
            case UnitType.Troops: return unitStat.troopsDMG;
            case UnitType.ArmorTeam: return unitStat.armorTeamDMG;
            case UnitType.AirForce: return unitStat.airForceDMG;
        }
        return 0;
    }

    private float GetAttackInterval()
    {
        switch (unitType)
        {
            case UnitType.Troops: return unitStat.troopsAttackSpeed;
            case UnitType.ArmorTeam: return unitStat.armorTeamAttackSpeed;
            case UnitType.AirForce: return unitStat.airForceAttackSpeed;
        }
        return 1f;
    }

}
