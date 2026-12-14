using UnityEngine;

/// <summary>
/// 작업대 상호작용 요청이 들어오는지 콘솔에서 확인하는 테스트 컴포넌트다.
/// </summary>
public class InteractionTestTarget : MonoBehaviour, IInteractable
{
    public void Interact(PlayerInteraction player)
    {
        Debug.Log("작업대 상호작용");
    }
}
