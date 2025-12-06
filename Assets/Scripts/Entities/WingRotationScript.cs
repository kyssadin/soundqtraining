using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WingRotationScript : MonoBehaviour
{

    public float rotationSpeed = 90f;

    void Update()
    {
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
    }
}
