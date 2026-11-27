using UnityEngine;
using UnityEngine.Events;

public enum InteractableType
{ 
    Button,
    Move
}

public class InteractableTag : MonoBehaviour
{
    public InteractableType interactableTag;

    public UnityEvent StartInteract;
    public UnityEvent StopInteract;
}