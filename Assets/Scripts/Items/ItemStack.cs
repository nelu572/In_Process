using System;
using UnityEngine;

/// <summary>
/// 아이템 종류 하나와 그 수량을 담는 데이터다.
/// </summary>
[Serializable]
public struct ItemStack
{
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
}
