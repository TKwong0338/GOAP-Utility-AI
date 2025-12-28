using UnityEngine;
using UnityEngine.EventSystems;

public class PointerAttackPoint : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        if (MissileSelectionManager.Instance != null && MissileSelectionManager.Instance.HasSelectedMissile())
        {
            MissileSelectionManager.Instance.CommandAttack(transform);
            return;
        }

        if (UnitSelectionManager.Instance != null && UnitSelectionManager.Instance.HasSelectedUnit())
        {
            UnitSelectionManager.Instance.CommandMove(transform);
        }
    }



}
