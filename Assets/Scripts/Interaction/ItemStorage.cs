using UnityEngine;

/// <summary>
/// 선택한 핫바 칸과 재료를 주고받는 작업장 보관함이다.
/// </summary>
public sealed class ItemStorage : MonoBehaviour, IInteractable
{
    public const int SlotCount = 18;

    private readonly Item[] slots = new Item[SlotCount];

    public void Interact(PlayerInteraction player)
    {
        player.OpenStorage(this);
    }

    public ItemStack GetSlotStack(int index)
    {
        Item item = slots[index];
        return item != null ? item.Stack : default;
    }

    public void Deposit(int index, PlayerHotbar hotbar, bool all)
    {
        Item held = hotbar.SelectedItem;
        if (held == null)
            return;

        ItemStack stored = GetSlotStack(index);
        int requested = all ? held.Stack.Quantity : 1;
        int quantity = Mathf.Min(requested, stored.GetSlotSpace(held.Stack.Definition));
        if (quantity == 0)
            return;

        if (stored.IsEmpty)
        {
            Item portion = hotbar.TakeFromSelectedSlot(quantity);
            slots[index] = portion;
            portion.gameObject.SetActive(false);
            portion.transform.SetParent(transform, true);
        }
        else
        {
            slots[index].SetQuantity(stored.Quantity + quantity);
            hotbar.ReduceSelectedQuantity(quantity);
        }
    }

    public void Withdraw(int index, PlayerHotbar hotbar)
    {
        Item stored = slots[index];
        if (stored == null)
            return;

        int available = stored.Stack.Quantity;
        if (hotbar.AddToSelectedSlot(stored) == available)
            slots[index] = null;
    }
}
