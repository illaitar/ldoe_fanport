// PORTED_CLASS: AnimatedChestContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public class AnimatedChestContainer : global::UnityEngine.MonoBehaviour
{
    public global::UnityEngine.Transform RotatedTransform;
    public global::UnityEngine.Vector3 InitRotation;
    public global::UnityEngine.Vector3 MaxRotationAngle;
    [global::UnityEngine.SerializeField]
    private float _rotateSpeed = 10f;
    private bool _isEnable;
    private global::UnityEngine.Quaternion _targetRotate;

    // PORTED_RVA: 0x44c6a30
    public void StateSwitcher(float percent, bool isInstance)
    {
        _isEnable = !isInstance;
        _targetRotate = global::UnityEngine.Quaternion.Euler(InitRotation + (MaxRotationAngle - InitRotation) * percent);
        if (isInstance)
        {
            RotatedTransform.localRotation = _targetRotate;
        }
    }

    // PORTED_RVA: 0x44c6ad8
    private void LateUpdate()
    {
        if (_isEnable)
        {
            RotatedTransform.localRotation = global::UnityEngine.Quaternion.Lerp(
                RotatedTransform.localRotation,
                _targetRotate,
                global::UnityEngine.Time.deltaTime * _rotateSpeed);
        }
    }

    // PORTED_RVA: 0x44c6b7c
    public void Dispose()
    {
        _isEnable = false;
    }

    // PORTED_RVA: 0x44c6b84
    public AnimatedChestContainer()
    {
    }
}
