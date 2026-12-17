using TMPro;
using UnityEngine;

/// <summary>
/// 시선으로 대상을 찾아 상호작용과 집기 및 놓기 입력을 처리하는 플레이어 컴포넌트다.
/// </summary>
[DefaultExecutionOrder(10)] // 시점과 커서 상태가 갱신된 뒤 상호작용을 처리한다.
[RequireComponent(typeof(PlayerInputHandler), typeof(PlayerHotbar), typeof(PlayerMovement))]
public class PlayerInteraction : MonoBehaviour
{
    private const float MinThrowDistance = 0.75f; // 카메라 앞쪽으로 아이템이 출발할 최소 거리

    [SerializeField] private Transform cameraTransform;
    [SerializeField, Min(0f)] private float interactionDistance = 3f; // 플레이어가 상호작용 가능한 거리
    [SerializeField] private GameObject interactionPanel;
    [SerializeField] private TMP_Text interactKey;
    [SerializeField] private TMP_Text itemHint;
    [SerializeField] private GameObject crosshair;
    [SerializeField] private CanvasGroup hotbarPanel;
    [SerializeField] private GameObject storagePanel;
    [SerializeField] private StorageSlot[] storageSlots;
    [SerializeField, Min(0f)] private float throwForwardSpeed = 1.6f;
    [SerializeField, Min(0f)] private float throwUpSpeed = 1.4f;

    private PlayerInputHandler playerInputHandler;
    private PlayerHotbar hotbar;
    private PlayerMovement movement;

    private void Awake()
    {
        playerInputHandler = GetComponent<PlayerInputHandler>();
        hotbar = GetComponent<PlayerHotbar>();
        movement = GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        if (movement.IsMenuOpen)
        {
            if (playerInputHandler.InteractPressed || playerInputHandler.UnlockCursorPressed)
                SetStorageOpen(false);
            else
                SelectHotbarSlot();

            return;
        }

        // 커서가 풀려 있을 때는 화면 UI 조작에 입력을 사용한다.
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            interactionPanel.SetActive(false);
            return;
        }

        SelectHotbarSlot();
        IInteractable target = FindTarget(out WorkbenchInput workbench);
        if (playerInputHandler.InteractPressed || playerInputHandler.PickUpPressed || playerInputHandler.PutDownPressed)
        {
            if (playerInputHandler.InteractPressed && target != null && target is not Item)
                target.Interact(this);
            else if (playerInputHandler.PickUpPressed && target is Item item)
                item.Interact(this);
            else if (playerInputHandler.PutDownPressed && hotbar.SelectedItem != null)
                PutDown(workbench);

            if (movement.IsMenuOpen)
                return;

            target = FindTarget(out workbench);
        }

        UpdateHint(target);
    }

    private void SelectHotbarSlot()
    {
        int slotPressed = playerInputHandler.HotbarSlotPressed;
        if (slotPressed >= 0)
            hotbar.SelectSlot(slotPressed);
    }

    public void OpenStorage(ItemStorage storage)
    {
        for (int i = 0; i < storageSlots.Length; i++)
            storageSlots[i].Bind(storage, i, hotbar, playerInputHandler);

        SetStorageOpen(true);
    }

    private void SetStorageOpen(bool open)
    {
        movement.SetMenuOpen(open);
        hotbarPanel.blocksRaycasts = open;
        interactionPanel.SetActive(false);
        crosshair.SetActive(!open);
        storagePanel.SetActive(open);
    }

    private void UpdateHint(IInteractable target)
    {
        if (target is ItemStorage)
        {
            interactionPanel.SetActive(false);
            return;
        }

        string keyHint = target is Item ? "LMB" : target != null ? "E" : string.Empty;
        if (hotbar.SelectedItem != null)
        {
            string putDownKey = playerInputHandler.DropAllModifierHeld ? "Shift + RMB" : "RMB";
            keyHint = keyHint.Length == 0 ? putDownKey : $"{keyHint} / {putDownKey}";
        }

        interactionPanel.SetActive(keyHint.Length > 0);
        interactKey.text = keyHint;
        if (target is Item item)
        {
            ItemStack stack = item.Stack;
            ItemSO definition = stack.Definition;
            string itemName = string.IsNullOrWhiteSpace(definition.DisplayName) ? definition.name : definition.DisplayName;
            itemHint.text = $"{itemName} ×{stack.Quantity}";
            itemHint.gameObject.SetActive(true);
        }
        else
        {
            itemHint.gameObject.SetActive(false);
        }
    }

    public void PickUp(Item item)
    {
        hotbar.AddToSelectedSlot(item);
    }

    /// <summary>
    /// 손의 아이템을 앞으로 던지거나 작업대가 받을 수 있는 수량만 내려놓는다.
    /// </summary>
    private void PutDown(WorkbenchInput workbench)
    {
        Item held = hotbar.SelectedItem;
        int quantity = playerInputHandler.DropAllModifierHeld ? held.Stack.Quantity : 1;
        Vector3 releasePosition = default;
        if (workbench == null)
        {
            Vector3 forward = transform.forward;
            releasePosition = held.transform.position;
            float forwardDistance = Vector3.Dot(releasePosition - cameraTransform.position, forward);
            // 아래를 볼 때도 몸 안에서 던지지 않도록 출발 위치를 앞쪽으로 옮긴다.
            releasePosition += forward * Mathf.Max(0f, MinThrowDistance - forwardDistance);
            if (!held.CanThrowFrom(cameraTransform, releasePosition))
                return;
        }
        else
        {
            quantity = workbench.GetAcceptedQuantity(held.Stack, quantity);
            if (quantity == 0)
                return;
        }

        Item portion = hotbar.TakeFromSelectedSlot(quantity);
        if (workbench != null)
            workbench.Place(portion);
        else
            portion.Throw(releasePosition, transform.forward * throwForwardSpeed + Vector3.up * throwUpSpeed);
    }

    /// <summary>
    /// 시선에 처음 닿은 물체를 기준으로 상호작용 대상을 찾는다.
    /// </summary>
    private IInteractable FindTarget(out WorkbenchInput workbench)
    {
        workbench = null;
        if (!Physics.Raycast(cameraTransform.position, cameraTransform.forward, out RaycastHit hit,
            interactionDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            return null;

        workbench = hit.collider.GetComponentInParent<WorkbenchInput>();
        IInteractable target = hit.collider.GetComponentInParent<IInteractable>();

        // 빈 스택에는 집기 안내를 띄우지 않는다.
        if (target is Item item && item.Stack.IsEmpty)
            return null;

        return target;
    }
}
