using UnityEngine;

public class SimpleCameraMove : MonoBehaviour
{
    public float speed = 10f;
    public float fixedY = 5f;  

    void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        transform.position += new Vector3(x, 0, z) * speed * Time.deltaTime;

        // Lock Y-axis
        transform.position = new Vector3(
            transform.position.x,
            fixedY,
            transform.position.z
        );
           
    }
}
