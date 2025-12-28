using UnityEngine;

public class MissileSelectionManager : MonoBehaviour
{
    public static MissileSelectionManager Instance;

    private MissileAttack selectedMissile;

    private void Awake()
    {
        Instance = this;
    }

    public void SelectMissile(MissileAttack missile)
    {
        selectedMissile = missile;
    }

    public void CommandAttack(Transform attackPoint)
    {
        if (selectedMissile != null)
        {
            selectedMissile.SetTarget(attackPoint);
            selectedMissile = null;
        }
    }

    public bool HasSelectedMissile()
    {
        return selectedMissile != null;
    }
}
