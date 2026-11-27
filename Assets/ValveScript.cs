using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

public class ValveScript : MonoBehaviour
{
    Plane plane;
    private bool IsUsing = false;
    [SerializeField] Transform CameraTransform;
    private float hit;
    private float LastAngle;
    private Quaternion StartAngle;
    public float MaxAngle;
    private float TotalRotation;
    private Vector3 OriginalZ;
    private Vector3 OriginalY;
    private float angle;
    
    [System.Serializable]
    public class ValveMove : UnityEvent<float> { }
    public ValveMove ValveMoveEvent;
    private float percentage;

    private void Start()
    {
        StartAngle = transform.rotation;
        OriginalZ = transform.forward;
        OriginalY = transform.up;
    }
    private void Update()
    {
        plane = new Plane(OriginalZ, transform.position);
        Ray ray = new Ray(CameraTransform.position, CameraTransform.forward);
        plane.Raycast(ray, out hit);
        Vector3 point = ray.GetPoint(hit);
        Vector3 relativePoint = point - transform.position;
        angle = Vector3.SignedAngle(OriginalY, relativePoint, OriginalZ);
        float rotationAmount = Mathf.DeltaAngle(LastAngle, angle);
        if (IsUsing == false)
            return;
        TotalRotation += rotationAmount;
        LastAngle = angle;
        TotalRotation = Mathf.Clamp(TotalRotation, 0f, MaxAngle);
        Quaternion QTAngleToBe = Quaternion.AngleAxis(TotalRotation, OriginalZ);
        QTAngleToBe = QTAngleToBe * StartAngle;
        transform.rotation = QTAngleToBe;
        
        percentage = (TotalRotation / MaxAngle) * 100;
        ValveMoveEvent.Invoke(percentage);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void ValveMoveStart()
    {
        LastAngle = angle;
        IsUsing = true;
    }

    public void ValveMoveStop()
    {
        IsUsing = false;
    }
}
