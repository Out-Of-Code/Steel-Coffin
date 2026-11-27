using System.Collections;
using UnityEngine;

public class ClickButton : MonoBehaviour
{
    public void Click()
    {
        StartCoroutine(ClickRoutine());
    }
    IEnumerator ClickRoutine()
    {
        transform.localScale = new Vector3(0.5f, 0.5f, 0.01f);
        yield return new WaitForSeconds(0.5f);
        transform.localScale = new Vector3(0.5f, 0.5f, 0.1f);
    }
}
