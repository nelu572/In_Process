using TMPro;
using UnityEngine;

// Use the view and cursor state that PlayerMovement updated this frame.
[DefaultExecutionOrder(10)]
[DisallowMultipleComponent]
[RequireComponent(typeof(PlayerInputHandler))]
public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField, Min(0f)] private float interactionDistance = 3f;
    [SerializeField] private TMP_Text interactionHint;

    private PlayerInputHandler playerInputHandler;

    private void Awake()
    {
        playerInputHandler = GetComponent<PlayerInputHandler>();
    }

    private void Update()
    {
        if (Cursor.lockState != CursorLockMode.Locked || cameraTransform == null)
        {
            ShowHint(false);
            return;
        }

        if (!Physics.Raycast(cameraTransform.position, cameraTransform.forward, out RaycastHit hit,
            interactionDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            ShowHint(false);
            return;
        }

        IInteractable target = hit.collider.GetComponentInParent<IInteractable>();
        bool canInteract = target != null &&
            (!(target is Behaviour behaviour) || behaviour.isActiveAndEnabled);

        ShowHint(canInteract);
        if (canInteract && playerInputHandler.InteractPressed)
            target.Interact(gameObject);
    }

    private void OnDisable()
    {
        ShowHint(false);
    }

    private void ShowHint(bool visible)
    {
        if (interactionHint != null)
            interactionHint.enabled = visible;
    }
}
