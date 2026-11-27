using UnityEngine;

public class ToggleButton : MonoBehaviour
{
    public bool On;
    public void Click()
    {
        On = !On;
        if (On)
        {
            transform.localScale = new Vector3(0.5f, 0.5f, 0.01f);
        }
        else if (!On)
        {
            transform.localScale = new Vector3(0.5f, 0.5f, 0.1f);
        }
    }
}
