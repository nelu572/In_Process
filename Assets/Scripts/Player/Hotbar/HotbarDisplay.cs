using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 씬에 배치된 핫바 슬롯에 아이템과 선택 상태를 표시하는 컴포넌트다.
/// </summary>
public sealed class HotbarDisplay : MonoBehaviour
{
    [SerializeField] private PlayerHotbar hotbar;
    [SerializeField] private SlotDisplay[] slots;

    private void OnEnable()
    {
        hotbar.Changed += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        hotbar.Changed -= Refresh;
    }

    private void Refresh()
    {
        for (int index = 0; index < slots.Length; index++)
            slots[index].Show(hotbar.GetSlotStack(index), index == hotbar.SelectedSlotIndex);
    }

    [Serializable]
    private sealed class SlotDisplay
    {
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text itemName;
        [SerializeField] private TMP_Text quantity;
        [SerializeField] private Image selection;

        public void Show(ItemStack stack, bool selected)
        {
            selection.enabled = selected;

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
}
