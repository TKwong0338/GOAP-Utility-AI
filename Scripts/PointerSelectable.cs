using UnityEngine;
using UnityEngine.EventSystems;

public class PointerSelectable : MonoBehaviour, IPointerClickHandler
{
    private MoveUnit unit;

    private void Awake()
    {
        unit = GetComponent<MoveUnit>();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (unit != null)
        {
            UnitSelectionManager.Instance.SelectUnit(unit);
        }
    }
}
