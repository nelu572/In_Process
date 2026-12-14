using UnityEngine;

/// <summary>
/// 아이템 한 종류가 공유하는 표시 이름과 아이콘을 담는 SO다.
/// </summary>
[CreateAssetMenu(menuName = "SO/Items/Item")]
public sealed class ItemSO : ScriptableObject
{
    [SerializeField] private string displayName;
    [SerializeField] private Sprite icon;

    public string DisplayName => displayName;
    public Sprite Icon => icon;
}
