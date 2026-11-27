using System.Collections;
using UnityEngine;

public class SpeedGauge : MonoBehaviour
{
    public Transform TopPos;
    public Transform BottomPos;
    public GameObject Indicator;
    public float Speed;
    public float MaxSpeed;

    public void ChangeGaugePos(float percentage)
    {
        Speed = (percentage / 100) * MaxSpeed;

        float t = Mathf.InverseLerp(0, MaxSpeed, Speed);
        float angle = Mathf.Lerp(60f, -240f, t);

        Indicator.transform.rotation =
            Quaternion.AngleAxis(angle - 60f, TopPos.up) * TopPos.rotation;
    }
}
