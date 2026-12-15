using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    public string prompt = "Press E to interact"; //what to show when we get near object
    public virtual bool CanInteract => true; //if object is interatable or not
    public abstract void Interact(); //evry obj has own interact
}