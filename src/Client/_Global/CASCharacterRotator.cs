// PORTED_CLASS: CASCharacterRotator
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public class CASCharacterRotator : global::UnityEngine.MonoBehaviour
{
    [global::UnityEngine.SerializeField]
    private float _rotationSpeed = 50f;
    [global::UnityEngine.SerializeField]
    private global::UnityEngine.GameObject _targetPanel;
    private bool _isDragging;
    private global::UnityEngine.Vector3 _lastMousePosition;

    // PORTED_RVA: 0x44ac410
    private void Update()
    {
        if (global::UnityEngine.Input.GetMouseButtonDown(0) && IsPointerOverUIObject(_targetPanel))
        {
            _isDragging = true;
            _lastMousePosition = global::UnityEngine.Input.mousePosition;
        }
        if (global::UnityEngine.Input.GetMouseButtonUp(0))
        {
            _isDragging = false;
        }
        else if (_isDragging && global::UnityEngine.Input.GetMouseButton(0))
        {
            global::UnityEngine.Vector3 delta = global::UnityEngine.Input.mousePosition - _lastMousePosition;
            if (delta != global::UnityEngine.Vector3.zero)
            {
                transform.Rotate(global::UnityEngine.Vector3.up, -(delta.x * _rotationSpeed) * global::UnityEngine.Time.deltaTime);
            }
            _lastMousePosition = global::UnityEngine.Input.mousePosition;
        }
    }

    // PORTED_RVA: 0x44ac5b0
    private bool IsPointerOverUIObject(global::UnityEngine.GameObject target)
    {
        var eventData = new global::UnityEngine.EventSystems.PointerEventData(global::UnityEngine.EventSystems.EventSystem.current)
        {
            position = global::UnityEngine.Input.mousePosition
        };
        var results = new global::System.Collections.Generic.List<global::UnityEngine.EventSystems.RaycastResult>();
        global::UnityEngine.EventSystems.EventSystem.current.RaycastAll(eventData, results);
        foreach (var result in results)
        {
            if (result.gameObject == target)
            {
                return true;
            }
        }
        return false;
    }

    // PORTED_RVA: 0x44ac7fc
    public CASCharacterRotator()
    {
    }
}
