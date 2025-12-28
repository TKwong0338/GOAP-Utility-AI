using UnityEngine;
using UnityEngine.EventSystems;

public class PointerTerrain : MonoBehaviour, IPointerClickHandler
{
    private TerrainZone terrainZone;
    private MoveUnit unit;
    private void Awake()
    {
        terrainZone = GetComponent<TerrainZone>();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        //Check if the pointer is over a unit
        GameObject selectedObject = eventData.pointerCurrentRaycast.gameObject;

        if (selectedObject != null)
        {
            //If the clicked object is a unit, allow selection
            if (selectedObject.CompareTag("Troops") ||
                selectedObject.CompareTag("Armor Team") ||
                selectedObject.CompareTag("Air Force"))
            {
                UnitSelectionManager.Instance.SelectUnit(unit);
                return;
            }
        }

        //Treat as territory click
        if (terrainZone != null)
        {
            if (terrainZone.IsBlocked)
            {
                return;
            }

            UnitSelectionManager.Instance.CommandMove(transform);
        }
    }
}
