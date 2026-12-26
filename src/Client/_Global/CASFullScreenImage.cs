// PORTED_CLASS: CASFullScreenImage
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public class CASFullScreenImage : global::UnityEngine.MonoBehaviour, global::UnityEngine.EventSystems.IPointerClickHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IDragHandler, global::UnityEngine.EventSystems.IScrollHandler
{
    [global::UnityEngine.SerializeField]
    private global::UnityEngine.GameObject _targetPanel;
    [global::UnityEngine.SerializeField]
    private global::UnityEngine.GameObject _targetButtons;
    [global::UnityEngine.SerializeField]
    private global::UnityEngine.GameObject _layout;
    [global::UnityEngine.SerializeField]
    private global::UnityEngine.GameObject _fsLayout;
    [global::UnityEngine.SerializeField]
    private global::UnityEngine.RectTransform _defaultImageTransform;
    [global::UnityEngine.SerializeField]
    private global::UnityEngine.RectTransform _defaultButtonsTransform;
    [global::UnityEngine.SerializeField]
    private global::UnityEngine.RectTransform _fullScreenImageTransform;
    [global::UnityEngine.SerializeField]
    private global::UnityEngine.RectTransform _fullScreenButtonsTransform;
    [global::UnityEngine.SerializeField]
    private float _zoomSpeed = 0.1f;
    [global::UnityEngine.SerializeField]
    private float _maxZoom = 2f;
    [global::UnityEngine.SerializeField]
    private float _minZoom = 0.5f;
    private float _currentZoom;
    private global::UnityEngine.RectTransform _rectTransform;
    private global::UnityEngine.Vector2 _originalSize;
    private global::UnityEngine.Vector2 _originalPosition;
    private bool _isFullScreen;
    private float _doubleClickTime = 0.3f;
    private float _lastClickTime;

    // PORTED_RVA: 0x44ac80c
    public void OnPointerClick(global::UnityEngine.EventSystems.PointerEventData eventData)
    {
        if (eventData.clickCount == 2 && global::UnityEngine.Time.time - _lastClickTime < _doubleClickTime)
        {
            ToggleFullScreen();
        }
        _lastClickTime = global::UnityEngine.Time.time;
    }

    // PORTED_RVA: 0x44aca30
    public void OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
    {
        if (_isFullScreen)
        {
            _rectTransform.anchoredPosition += eventData.delta;
        }
    }

    // PORTED_RVA: 0x44aca90
    public void OnScroll(global::UnityEngine.EventSystems.PointerEventData eventData)
    {
        if (!_isFullScreen)
        {
            return;
        }
        global::UnityEngine.Vector3 newScale = _rectTransform.localScale * (1f + eventData.scrollDelta.y * _zoomSpeed);
        if (newScale.z < _minZoom)
        {
            _currentZoom = _minZoom;
            _rectTransform.localScale = global::UnityEngine.Vector3.one * _minZoom;
        }
        else if (newScale.z > _maxZoom)
        {
            _currentZoom = _maxZoom;
            _rectTransform.localScale = global::UnityEngine.Vector3.one * _maxZoom;
        }
        else
        {
            _currentZoom = newScale.z;
            _rectTransform.localScale = newScale;
        }
    }

    // PORTED_RVA: 0x44acbc0
    private void Update()
    {
        if (global::UnityEngine.Input.GetKeyDown(global::UnityEngine.KeyCode.Escape) && _isFullScreen)
        {
            _targetPanel.transform.SetParent(_defaultImageTransform);
            _targetButtons.transform.SetParent(_defaultButtonsTransform);
            _layout.SetActive(true);
            _fsLayout.SetActive(false);
            _rectTransform.localScale = global::UnityEngine.Vector3.one;
            _currentZoom = 1f;
            _rectTransform = _targetPanel.transform as global::UnityEngine.RectTransform;
            _isFullScreen = !_isFullScreen;
        }
    }

    // PORTED_RVA: 0x44ac85c
    private void ToggleFullScreen()
    {
        if (!_isFullScreen)
        {
            _targetButtons.transform.SetParent(_fullScreenButtonsTransform);
            _targetPanel.transform.SetParent(_fullScreenImageTransform);
            _layout.SetActive(true);
            _fsLayout.SetActive(true);
        }
        else
        {
            _targetPanel.transform.SetParent(_defaultImageTransform);
            _targetButtons.transform.SetParent(_defaultButtonsTransform);
            _layout.SetActive(true);
            _fsLayout.SetActive(false);
            _rectTransform.localScale = global::UnityEngine.Vector3.one;
            _currentZoom = 1f;
        }
        _rectTransform = (global::UnityEngine.RectTransform)_targetPanel.transform;
        _isFullScreen = !_isFullScreen;
    }

    // PORTED_RVA: 0x44acd40
    private void resetAnchors(global::UnityEngine.RectTransform uiElement)
    {
        uiElement.anchorMin = global::UnityEngine.Vector2.zero;
        uiElement.anchorMax = global::UnityEngine.Vector2.one;
        uiElement.offsetMin = global::UnityEngine.Vector2.zero;
        uiElement.offsetMax = global::UnityEngine.Vector2.zero;
    }

    // PORTED_RVA: 0x44ace44
    public CASFullScreenImage()
    {
    }
}
