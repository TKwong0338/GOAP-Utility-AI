using UnityEngine;

public class APManager : MonoBehaviour
{
    public AttackPointType attackPointType;

    [SerializeField]
    private float attackPointHP;
    private bool isDead = false;
    private void Start()
    {
        SetAttackPointHP();
    }

    private void SetAttackPointHP()
    {
        switch (attackPointType)
        {
            case AttackPointType.Yellow:
                attackPointHP = 10000f;
                break;

            case AttackPointType.Red:
                attackPointHP = 10000f * 2;
                break;

            case AttackPointType.Black:
                attackPointHP = 10000f * 3;
                break;
        }
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        attackPointHP -= amount;

        if (attackPointHP <= 0)
        {
            isDead = true;
            Destroy(gameObject);
        }
    }

    public void MissileAttack()
    {
        Destroy(gameObject);
    }

    public bool GetIsDead()
    {
       return isDead;
    }

}
