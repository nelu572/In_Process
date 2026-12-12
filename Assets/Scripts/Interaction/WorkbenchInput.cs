using TMPro;
using UnityEngine;

/// <summary>
/// 지정된 종류의 재료를 남은 필요량만큼 받는 작업대 입력 컴포넌트다.
/// </summary>
public class WorkbenchInput : MonoBehaviour
{
    [SerializeField] private ItemSO requiredItem;
    [SerializeField, Min(1)] private int requiredQuantity = 20;
    [SerializeField] private Transform placementPoint;
    [SerializeField] private TMP_Text quantityLabel;

    private Item receivedItem;

    public int RequiredQuantity => requiredQuantity;
    public int ReceivedQuantity => receivedItem == null ? 0 : receivedItem.Stack.Quantity;

    private void Start()
    {
        RefreshLabel();
    }

    /// <summary>
    /// 요청 수량 중 작업대가 받을 수 있는 수량을 계산한다.
    /// </summary>
    public int GetAcceptedQuantity(ItemStack stack, int requestedQuantity)
    {
        if (stack.IsEmpty || stack.Definition != requiredItem)
            return 0;

        int availableQuantity = Mathf.Min(stack.Quantity, requiredQuantity - ReceivedQuantity);
        return Mathf.Max(0, Mathf.Min(requestedQuantity, availableQuantity));
    }

    /// <summary>
    /// 받은 재료를 작업대의 지정 위치에 놓고 수량을 합친다.
    /// </summary>
    public void Place(Item portion)
    {
        if (receivedItem == null)
        {
            receivedItem = portion;
            receivedItem.AttachTo(placementPoint);
        }
        else
        {
            receivedItem.SetQuantity(ReceivedQuantity + portion.Stack.Quantity);
            portion.SetQuantity(0);
        }

        RefreshLabel();
    }

    private void RefreshLabel()
    {
        if (quantityLabel != null)
            quantityLabel.SetText("{0}/{1}", ReceivedQuantity, requiredQuantity);
    }
}
