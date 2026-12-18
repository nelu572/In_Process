using System;
using UnityEngine;

/// <summary>
/// 플레이어가 들고 있는 아이템과 핫바 슬롯을 관리하는 컴포넌트다.
/// </summary>
public sealed class PlayerHotbar : MonoBehaviour
{
    public const int SlotCount = 9;

    [SerializeField] private Transform holdPoint;

    public int SelectedSlotIndex { get; private set; }
    public Item SelectedItem => slots[SelectedSlotIndex];
    public event Action Changed;

    private readonly Item[] slots = new Item[SlotCount];

    public ItemStack GetSlotStack(int index)
    {
        Item item = slots[index];
        return item != null ? item.Stack : default;
    }

    public void SelectSlot(int index)
    {
        if (SelectedSlotIndex == index)
            return;

        if (SelectedItem != null)
            SelectedItem.gameObject.SetActive(false);

        SelectedSlotIndex = index;
        if (SelectedItem != null)
            SelectedItem.gameObject.SetActive(true);

        Changed?.Invoke();
    }

    /// <summary>
    /// 월드나 보관함에서 선택한 칸에 담은 수량을 반환한다.
    /// </summary>
    public int AddToSelectedSlot(Item item)
    {
        ItemStack source = item.Stack;
        ItemStack selectedStack = GetSlotStack(SelectedSlotIndex);
        int quantity = Mathf.Min(source.Quantity, selectedStack.GetSlotSpace(source.Definition));
        if (quantity <= 0)
            return 0;

        if (selectedStack.IsEmpty)
        {
            Item pickedUp = quantity == source.Quantity ? item : item.SplitOff(quantity);
            pickedUp.gameObject.SetActive(true);
            pickedUp.AttachTo(holdPoint);
            slots[SelectedSlotIndex] = pickedUp;
        }
        else
        {
            SelectedItem.SetQuantity(selectedStack.Quantity + quantity);
            item.SetQuantity(source.Quantity - quantity);
        }

        Changed?.Invoke();
        return quantity;
    }

    /// <summary>
    /// 선택한 칸에서 요청한 수량만큼 아이템을 꺼낸다.
    /// </summary>
    /// <param name="quantity">선택 칸에 들어 있는 수량 이내의 양수다.</param>
    public Item TakeFromSelectedSlot(int quantity)
    {
        Item selectedItem = SelectedItem;
        Item portion = selectedItem;
        if (quantity < selectedItem.Stack.Quantity)
            portion = selectedItem.SplitOff(quantity);
        else
            slots[SelectedSlotIndex] = null;

        Changed?.Invoke();
        return portion;
    }

    public void ReduceSelectedQuantity(int quantity)
    {
        int remaining = SelectedItem.Stack.Quantity - quantity;
        SelectedItem.SetQuantity(remaining);
        if (remaining == 0)
            slots[SelectedSlotIndex] = null;

        Changed?.Invoke();
    }
}
