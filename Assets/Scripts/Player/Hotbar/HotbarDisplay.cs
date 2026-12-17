using UnityEngine;

/// <summary>
/// 씬에 배치된 핫바 슬롯에 아이템과 선택 상태를 표시하는 컴포넌트다.
/// </summary>
public sealed class HotbarDisplay : MonoBehaviour
{
    [SerializeField] private PlayerHotbar hotbar;
    [SerializeField] private ItemSlotDisplay[] slots;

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
        {
            slots[index].Show(hotbar.GetSlotStack(index));
            slots[index].SetHighlighted(index == hotbar.SelectedSlotIndex);
        }
    }
}
