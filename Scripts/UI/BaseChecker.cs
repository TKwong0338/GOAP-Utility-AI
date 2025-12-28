using UnityEngine;

public class BaseChecker : MonoBehaviour
{
    public GameObject losePannel;
    private GameObject basePoint;
    void Update()
    {
        basePoint = GameObject.FindWithTag("Base");
        if(basePoint == null)
        {
            losePannel.SetActive(true);
            enabled = false;
        }

    }
}
