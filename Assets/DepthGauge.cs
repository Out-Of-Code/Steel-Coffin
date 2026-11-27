using System.Collections;
using UnityEngine;

public class DepthGauge : MonoBehaviour
{
    public Transform TopPos;
    public Transform BottomPos;
    public GameObject Indicator;
    public float Depth;
    public float MaxDepth;

    public void ChangeGaugePos(float percentage)
    {
        Depth = (percentage / 100) * MaxDepth;
        Indicator.transform.position = Vector3.Lerp(TopPos.position, BottomPos.position, Mathf.InverseLerp(0, MaxDepth, Depth));
    }
}
