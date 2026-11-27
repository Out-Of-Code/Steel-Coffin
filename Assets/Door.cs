using System.Collections;
using UnityEngine;

public class Door : MonoBehaviour
{
    public Transform ClosePos;
    public Transform OpenPos;
    public bool isOpen = false;
    private float openTime = 1;

    public void openDoor()
    {
        isOpen = !isOpen;
        StopAllCoroutines();
        StartCoroutine(DoorMove((isOpen ? OpenPos : ClosePos)));
    }
    public IEnumerator DoorMove(Transform Pos)
    {
        while (transform.position != Pos.position)
        {
            transform.position = Vector3.MoveTowards(transform.position, Pos.position, Vector3.Distance(ClosePos.position, OpenPos.position) / openTime * Time.deltaTime);
            yield return null;
        }
    }
}
