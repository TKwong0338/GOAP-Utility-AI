using UnityEngine;

public class CameraClamp : MonoBehaviour
{
    [Header("Optional: object to follow")]
    public Transform target;

    [Header("Clamp ranges")]
    public float minX;
    public float maxX;  

    public float minZ;
    public float maxZ;

    void LateUpdate()
    {
        Vector3 pos = transform.position;

        // Clamp inside the ranges
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.z = Mathf.Clamp(pos.z, minZ, maxZ);

        transform.position = pos;
    }
}
