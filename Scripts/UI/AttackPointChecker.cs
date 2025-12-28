using UnityEngine;

public class AttackPointChecker : MonoBehaviour
{
    public GameObject finishPanel;

    void Update()
    {
        // Find all remaining attack points
        GameObject[] attackPoints = GameObject.FindGameObjectsWithTag("Attack Point");

        // If none remain -> activate UI
        if (attackPoints.Length == 0)
        {
            finishPanel.SetActive(true);
            enabled = false; 
        }
    }
}
