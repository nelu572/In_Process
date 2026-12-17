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
    public bool PickUpPressed { get; private set; }
    public bool PutDownPressed { get; private set; }
    public bool DropAllModifierHeld => isActiveAndEnabled && Keyboard.current?.shiftKey.isPressed == true;

    public int HotbarSlotPressed
    {
        get
        {
            Keyboard keyboard = Keyboard.current;
            if (!isActiveAndEnabled || keyboard == null)
                return -1;

            for (int slotIndex = 0; slotIndex < PlayerHotbar.SlotCount; slotIndex++)
            {
                Key key = Key.Digit1 + slotIndex;
                if (keyboard[key].wasPressedThisFrame)
                    return slotIndex;
            }

            return -1;
        }
    }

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
        // 보관함이 열려 커서가 풀린 상태에서도 같은 키로 닫을 수 있다.
        if (isActiveAndEnabled && callbackContext.performed)
            InteractPressed = true;
    }

    public void OnPickUp(InputAction.CallbackContext callbackContext)
    {
        // 커서 잠금을 되돌리는 첫 클릭에는 집기 입력을 기록하지 않는다.
        if (isActiveAndEnabled && callbackContext.performed && Cursor.lockState == CursorLockMode.Locked)
            PickUpPressed = true;
    }

    public void OnPutDown(InputAction.CallbackContext callbackContext)
    {
        if (isActiveAndEnabled && callbackContext.performed && Cursor.lockState == CursorLockMode.Locked)
            PutDownPressed = true;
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
        PickUpPressed = false;
        PutDownPressed = false;
    }
}
