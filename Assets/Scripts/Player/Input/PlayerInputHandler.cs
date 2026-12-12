using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class PlayerInputHandler : MonoBehaviour
{
    public Vector2 MoveInput { get; private set; }
    public Vector2 LookInput { get; private set; }
    public bool UnlockCursorPressed { get; private set; }
    public bool LockCursorPressed { get; private set; }
    public bool InteractPressed { get; private set; }

    public void OnMove(InputAction.CallbackContext callbackContext)
    {
        if (isActiveAndEnabled)
            MoveInput = callbackContext.ReadValue<Vector2>();
    }

    public void OnLook(InputAction.CallbackContext callbackContext)
    {
        if (isActiveAndEnabled)
            LookInput = callbackContext.ReadValue<Vector2>();
    }

    public void OnUnlockCursor(InputAction.CallbackContext callbackContext)
    {
        if (isActiveAndEnabled && callbackContext.performed)
            UnlockCursorPressed = true;
    }

    public void OnLockCursor(InputAction.CallbackContext callbackContext)
    {
        if (isActiveAndEnabled && callbackContext.performed)
            LockCursorPressed = true;
    }

    public void OnInteract(InputAction.CallbackContext callbackContext)
    {
        if (isActiveAndEnabled && callbackContext.performed)
            InteractPressed = true;
    }

    private void LateUpdate()
    {
        ResetFrameInput();
    }

    private void OnDisable()
    {
        MoveInput = Vector2.zero;
        ResetFrameInput();
    }

    private void ResetFrameInput()
    {
        LookInput = Vector2.zero;
        UnlockCursorPressed = false;
        LockCursorPressed = false;
        InteractPressed = false;
    }
}
