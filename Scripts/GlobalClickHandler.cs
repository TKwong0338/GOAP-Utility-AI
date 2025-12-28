using UnityEngine;
using UnityEngine.EventSystems;

public class GlobalClickHandler : MonoBehaviour
{
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            // Detect if pointer is over a UI element
            if (EventSystem.current.IsPointerOverGameObject())
                return;

            // Raycast into scene
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                return;
            }

            // Hit nothing → deselect all units
            UnitSelectionManager.Instance.DeselectAll();
        }
    }
}
