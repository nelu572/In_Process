using UnityEngine;

public class InteractionTestTarget : MonoBehaviour, IInteractable
{
    public void Interact(GameObject interactor)
    {
        Debug.Log($"[Interaction Test] {interactor.name} interacted with {name}.", this);
    }
}
