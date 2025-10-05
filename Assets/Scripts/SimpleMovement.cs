using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimpleMovement : MonoBehaviour
{
    public Transform targetPoint;
    public float rotationSpeed = 30f;
    public Vector3 rotationAxis = Vector3.up;

    private void Update()
    {
        if (targetPoint == null) return;
        transform.RotateAround(
            targetPoint.position,
            rotationAxis,
            rotationSpeed * Time.deltaTime);
    }
}
