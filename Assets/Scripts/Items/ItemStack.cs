using System;
using UnityEngine;

/// <summary>
/// 아이템 종류 하나와 그 수량을 담는 데이터다.
/// </summary>
[Serializable]
public struct ItemStack
{
    private const int MaxSlotQuantity = 99;

    [SerializeField] private ItemSO definition;
    [SerializeField, Min(1)] private int quantity;

    public ItemSO Definition => definition;
    public int Quantity => quantity;
    public bool IsEmpty => definition == null || quantity <= 0;

    public ItemStack(ItemSO definition, int quantity)
    {
        this.definition = definition;
        this.quantity = quantity;
    }

    /// <summary>
    /// 핫바나 보관함의 한 칸에 같은 종류의 재료를 더 담을 수 있는 수량을 반환한다.
    /// </summary>
    public int GetSlotSpace(ItemSO item)
    {
        if (IsEmpty)
            return MaxSlotQuantity;

        return definition == item ? Mathf.Max(0, MaxSlotQuantity - quantity) : 0;
    }
}
