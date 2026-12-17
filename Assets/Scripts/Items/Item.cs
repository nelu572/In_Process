using UnityEngine;

/// <summary>
/// 씬에서 집고 떨어뜨릴 수 있는 아이템의 공통 컴포넌트다.
/// </summary>
[RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
public class Item : MonoBehaviour, IInteractable
{
    [SerializeField] private ItemStack stack;

    public ItemStack Stack => stack;

    private BoxCollider itemCollider;
    private Rigidbody itemBody;
    private Transform restingParent; // 놓을 때 돌아갈 씬 계층의 부모

    private void Awake()
    {
        itemCollider = GetComponent<BoxCollider>();
        itemBody = GetComponent<Rigidbody>();
        restingParent = transform.parent;
    }

    public void Interact(PlayerInteraction player)
    {
        player.PickUp(this);
    }

    public void SetQuantity(int quantity)
    {
        stack = new ItemStack(stack.Definition, quantity);
        if (quantity == 0)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 같은 모양의 오브젝트를 만들어 요청한 수량만큼 옮긴다.
    /// </summary>
    public Item SplitOff(int quantity)
    {
        Item portion = Instantiate(this, transform.position, transform.rotation, transform.parent);
        portion.restingParent = restingParent;
        portion.SetQuantity(quantity);
        SetQuantity(stack.Quantity - quantity);
        return portion;
    }

    /// <summary>
    /// 들고 있는 동안 물리 충돌 없이 손 위치를 따라가게 한다.
    /// </summary>
    public void AttachTo(Transform holdPoint)
    {
        itemCollider.enabled = false;
        itemBody.isKinematic = true;

        transform.SetParent(holdPoint, true);
        transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
    }

    /// <summary>
    /// 손에서 아이템을 내보낼 경로와 현재 콜라이더 위치에 장애물이 있는지 확인한다.
    /// </summary>
    public bool CanThrowFrom(Transform view, Vector3 releasePosition)
    {
        // 손에 들린 동안 콜라이더가 꺼져 있으므로 현재 자세에서 중심과 크기를 계산한다.
        Vector3 centerOffset = transform.TransformPoint(itemCollider.center) - transform.position;
        Vector3 center = releasePosition + centerOffset;
        Vector3 halfExtents = Vector3.Scale(itemCollider.size * 0.5f, transform.lossyScale);
        halfExtents = new Vector3(Mathf.Abs(halfExtents.x), Mathf.Abs(halfExtents.y), Mathf.Abs(halfExtents.z));
        if (Physics.CheckBox(center, halfExtents, transform.rotation, Physics.AllLayers,
            QueryTriggerInteraction.Ignore))
            return false;

        Vector3 toCenter = center - view.position;
        return !Physics.Raycast(view.position, toCenter.normalized, toCenter.magnitude,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
    }

    /// <summary>
    /// 손에서 아이템을 떼어 지정한 위치와 속도로 날린다.
    /// </summary>
    public void Throw(Vector3 releasePosition, Vector3 velocity)
    {
        Quaternion releaseRotation = transform.rotation;
        transform.SetParent(restingParent, true);
        itemBody.position = releasePosition;
        itemBody.rotation = releaseRotation;

        itemBody.isKinematic = false;
        itemBody.linearVelocity = velocity;
        itemBody.angularVelocity = Vector3.zero;
        itemCollider.enabled = true;
    }
}
