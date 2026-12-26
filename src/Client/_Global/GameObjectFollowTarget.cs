// PORTED_CLASS: GameObjectFollowTarget
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public class GameObjectFollowTarget : global::UnityEngine.MonoBehaviour
{
    [global::UnityEngine.SerializeField]
    private bool _preserveY;

    // PORTED_RVA: 0x44b6d10
    public GameObjectFollowTarget()
    {
    }

    // PORTED_RVA: 0x44b6c90
    public void UpdatePosition(global::UnityEngine.Vector3 newPosition)
    {
        if (_preserveY)
        {
            newPosition.y = transform.position.y;
        }
        transform.position = newPosition;
    }
}
