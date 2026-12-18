using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(PlayerInputHandler))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField, Min(0f)] private float moveSpeed = 4.5f;
    [SerializeField, Min(0f)] private float mouseSensitivity = 0.12f;

    private CharacterController characterController;
    private PlayerInputHandler playerInputHandler;
    private float verticalVelocity;
    private float cameraPitch;

    public bool IsMenuOpen { get; private set; }

    public void SetMenuOpen(bool open)
    {
        IsMenuOpen = open;
        SetCursorLocked(!open);
    }

    private void Start()
    {
        characterController = GetComponent<CharacterController>();
        playerInputHandler = GetComponent<PlayerInputHandler>();

        if (cameraTransform == null)
        {
            enabled = false;
            return;
        }

        cameraPitch = Mathf.DeltaAngle(0f, cameraTransform.localEulerAngles.x);
        SetCursorLocked(true);
    }

    private void Update()
    {
        // 메뉴의 좌클릭은 커서 재잠금이나 시점 조작에 사용하지 않는다.
        if (IsMenuOpen)
            return;

        bool cursorLocked = Cursor.lockState == CursorLockMode.Locked;
        if (cursorLocked && playerInputHandler.UnlockCursorPressed)
            SetCursorLocked(false);
        else if (!cursorLocked && playerInputHandler.LockCursorPressed)
            SetCursorLocked(true);

        cursorLocked = Cursor.lockState == CursorLockMode.Locked;
        if (cursorLocked)
            RotateView(playerInputHandler.LookInput);

        Vector2 moveInput = cursorLocked ? playerInputHandler.MoveInput : Vector2.zero;
        MovePlayer(moveInput);
    }

    private void RotateView(Vector2 mouseDelta)
    {
        float yaw = mouseDelta.x * mouseSensitivity;
        transform.Rotate(0f, yaw, 0f);

        cameraPitch = Mathf.Clamp(cameraPitch - mouseDelta.y * mouseSensitivity, -85f, 85f);
        cameraTransform.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
    }

    private void MovePlayer(Vector2 input)
    {
        float deltaTime = Time.deltaTime;
        input = Vector2.ClampMagnitude(input, 1f);
        Vector3 horizontalVelocity = (transform.right * input.x + transform.forward * input.y) * moveSpeed;

        if (characterController.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;
        else
            verticalVelocity += Physics.gravity.y * deltaTime;

        Vector3 velocity = horizontalVelocity + Vector3.up * verticalVelocity;
        characterController.Move(velocity * deltaTime);
    }

    private void OnDisable()
    {
        SetCursorLocked(false);
    }

    private static void SetCursorLocked(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}
