using System;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;
public class Throttle : MonoBehaviour
{
    public float PlaneOffset;
    private Plane plane;
    private Vector3 OgTransPos;
    private float StartMovement;
    private Vector3 GrabbedOffset;
    private Vector3 CurrentOffset;
    private bool IsUsing = false;
    [SerializeField] Transform CameraTransform;
    public Transform  StartPos;
    public Transform  EndPos;
    public float MaxPos;
    public float TotalMovement;
    private Vector3 OriginalY;
    private Vector3 OriginalZ;
    private Vector3 OriginalX;
    [System.Serializable]
    public class ThrottleMove : UnityEvent<float> { }
    public ThrottleMove ThrottleMoveEvent;
    private float percentage;
    

    private void Start()
    {
        OriginalZ = transform.forward;
        OriginalX = transform.right;
        //we will assign MaxPos in the inspector to a gameobject simmilar to the depth gauge
        OriginalY = transform.up;
        MaxPos = Vector3.Distance(StartPos.position, EndPos.position);
    }
    private void Update()
    {
        if (IsUsing)
        {
            Ray ray = new Ray(CameraTransform.position, CameraTransform.forward);
            Physics.Raycast(ray, out RaycastHit hit);
            if (hit.transform == transform)
            {
                CurrentOffset = hit.point - transform.position;
                Vector3 relativePoint = CurrentOffset - GrabbedOffset;
                float OffsetAmount = Vector3.Dot(relativePoint, -OriginalY);
                TotalMovement += OffsetAmount;
                TotalMovement = Mathf.Clamp(TotalMovement, 0f, MaxPos);
                transform.position = Vector3.Lerp(StartPos.position, EndPos.position, TotalMovement / MaxPos);
                percentage = (TotalMovement / MaxPos) * 100;
                ThrottleMoveEvent.Invoke(percentage);
            }
            else
            {
                float hitf;
                if (plane.Raycast(ray, out hitf))
                {
                    Vector3 planePoint = ray.GetPoint(hitf);
                    CurrentOffset = planePoint - OgTransPos;
                    float OffsetAmount = Vector3.Dot(CurrentOffset - GrabbedOffset, -OriginalY);
                    TotalMovement = StartMovement + OffsetAmount + PlaneOffset;
                    transform.position = Vector3.Lerp(StartPos.position, EndPos.position, TotalMovement / MaxPos);
                    percentage = (TotalMovement / MaxPos) * 100;
                    ThrottleMoveEvent.Invoke(percentage);
                }
            }
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void ThrottleMoveStart()
    {
        Ray ray = new Ray(CameraTransform.position, CameraTransform.forward);
        Physics.Raycast(ray, out RaycastHit hit);
        if (hit.collider != null)
        {
            OgTransPos = transform.position;
            StartMovement = TotalMovement;
            plane = new Plane(OriginalX, hit.point);
            GrabbedOffset = hit.point - transform.position;
            IsUsing = true;
        }
        
    }

    public void ThrottleMoveStop()
    {
        IsUsing = false;
    }
}
