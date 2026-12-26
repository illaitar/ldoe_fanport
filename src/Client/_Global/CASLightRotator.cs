// PORTED_CLASS: CASLightRotator
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public class CASLightRotator : global::UnityEngine.MonoBehaviour
{
    [global::UnityEngine.SerializeField]
    private float _rotationSpeed = 5f;
    [global::UnityEngine.SerializeField]
    private global::UnityEngine.GameObject _targetPanel;
    [global::UnityEngine.SerializeField]
    private global::Assets.Core.Game.Battle.Location.SunLight.CASSunLightSystem _lightSystem;
    [global::UnityEngine.SerializeField]
    private global::UnityEngine.Transform _mainLight;
    [global::UnityEngine.SerializeField]
    private global::UnityEngine.Transform _mainLightMarker;
    private bool _isDragging;
    private global::UnityEngine.Vector3 _lastMousePosition;

    // PORTED_RVA: 0x44ace64
    private void Update()
    {
        if (global::UnityEngine.Input.GetMouseButtonDown(2) && IsPointerOverUIObject(_targetPanel))
        {
            _isDragging = true;
            _lastMousePosition = global::UnityEngine.Input.mousePosition;
        }
        if (global::UnityEngine.Input.GetMouseButtonUp(2))
        {
            _isDragging = false;
        }
        else if (_isDragging && global::UnityEngine.Input.GetMouseButton(2))
        {
            _lightSystem.SetRotationOverride(true);
            global::UnityEngine.Vector3 delta = global::UnityEngine.Input.mousePosition - _lastMousePosition;
            if (delta != global::UnityEngine.Vector3.zero)
            {
                float angle = -(delta.x * _rotationSpeed) * global::UnityEngine.Time.deltaTime;
                transform.Rotate(global::UnityEngine.Vector3.up, angle);
                _mainLight.Rotate(global::UnityEngine.Vector3.up, angle);
            }
            _lastMousePosition = global::UnityEngine.Input.mousePosition;
        }
    }

    // PORTED_RVA: 0x44ad05c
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

    // PORTED_RVA: 0x44ad2a8
    public CASLightRotator()
    {
    }
}
