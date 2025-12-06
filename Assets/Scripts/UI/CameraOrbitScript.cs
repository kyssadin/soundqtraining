using UnityEngine;

public class CameraOrbitScript : MonoBehaviour
{
    public Vector3 rotationSpeed = new Vector3(0, 5f, 0); // degrees per second

    void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }
}