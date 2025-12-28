using UnityEngine;
using UnityEngine.EventSystems;

public class PointerSelectableMissile : MonoBehaviour, IPointerClickHandler
{
    private MissileAttack missile;

    private void Awake()
    {
        missile = GetComponent<MissileAttack>();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (missile != null)
            MissileSelectionManager.Instance.SelectMissile(missile);
    }
}
