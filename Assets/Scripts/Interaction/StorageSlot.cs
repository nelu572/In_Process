using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 보관함의 한 칸을 표시하고 마우스 입력에 따라 재료를 옮기는 컴포넌트다.
/// </summary>
public sealed class StorageSlot : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private ItemSlotDisplay display;

    private ItemStorage storage;
    private PlayerHotbar hotbar;
    private PlayerInputHandler input;
    private int index;

    public void Bind(ItemStorage storage, int index, PlayerHotbar hotbar, PlayerInputHandler input)
    {
        this.storage = storage;
        this.index = index;
        this.hotbar = hotbar;
        this.input = input;
        display.Show(storage.GetSlotStack(index));
        display.SetHighlighted(false);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
            storage.Withdraw(index, hotbar);
        else if (eventData.button == PointerEventData.InputButton.Right)
            storage.Deposit(index, hotbar, input.DropAllModifierHeld);

        display.Show(storage.GetSlotStack(index));
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        display.SetHighlighted(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        display.SetHighlighted(false);
    }
}
