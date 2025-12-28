using UnityEngine;

public class UnitSelectionManager : MonoBehaviour
{
    public static UnitSelectionManager Instance;

    private MoveUnit selectedUnit;

    private void Awake()
    {
        Instance = this;
    }

    public void SelectUnit(MoveUnit unit)
    {
        selectedUnit = unit;
    }

    public void CommandMove(Transform target)
    {
        if (selectedUnit == null) return;

        selectedUnit.SetTarget(target);
    }

    public void DeselectAll()
    {
        if (selectedUnit != null)
        {
            selectedUnit = null;
        }
    }

    public bool HasSelectedUnit()
    {
        return selectedUnit != null;
    }
}
