using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 핫바와 보관함에서 한 칸의 아이템, 수량, 강조 표시를 담당하는 UI다.
/// </summary>
[Serializable]
public sealed class ItemSlotDisplay
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text itemName;
    [SerializeField] private TMP_Text quantity;
    [SerializeField] private Image selection;

    public void SetHighlighted(bool highlighted)
    {
        selection.enabled = highlighted;
    }

    public void Show(ItemStack stack)
    {
        ItemSO definition = stack.IsEmpty ? null : stack.Definition;
        Sprite sprite = definition != null ? definition.Icon : null;
        icon.sprite = sprite;
        icon.enabled = sprite != null;

        string displayName = string.Empty;
        if (definition != null && sprite == null)
            displayName = string.IsNullOrWhiteSpace(definition.DisplayName) ? definition.name : definition.DisplayName;

        itemName.text = displayName;
        quantity.text = stack.IsEmpty ? string.Empty : stack.Quantity.ToString();
    }
}
