// PORTED_CLASS: UnityEngine.UI.Extensions.ToolTip
namespace UnityEngine.UI.Extensions
{
    [RequireComponent(typeof(RectTransform))]
    [AddComponentMenu("UI/Extensions/Tooltip")]
    public class ToolTip : MonoBehaviour
    {
        private Text _text;
        private RectTransform _rectTransform;
        private bool _inside;
        private float width;
        private float height;
        private float YShift;
        private float xShift;
        private RenderMode _guiMode;
        private Camera _guiCamera;

        // PORTED_RVA: 0x9576fe8
        public void Awake()
        {
            Canvas componentInParent = GetComponentInParent<Canvas>();
            _guiCamera = componentInParent.worldCamera;
            _guiMode = componentInParent.renderMode;
            _rectTransform = GetComponent<RectTransform>();
            _text = GetComponentInChildren<Text>();
            _inside = false;
            xShift = 0f;
            YShift = -30f;
            gameObject.SetActive(false);
        }

        // PORTED_RVA: 0x95770f8
        public void SetTooltip(string ttext)
        {
            if (_guiMode == RenderMode.ScreenSpaceCamera)
            {
                _text.text = ttext;
                _rectTransform.sizeDelta = new Vector2(_text.preferredWidth + 40f, _text.preferredHeight + 25f);
                OnScreenSpaceCamera();
            }
        }

        // PORTED_RVA: 0x95773e0
        public void HideTooltip()
        {
            if (_guiMode == RenderMode.ScreenSpaceCamera)
            {
                gameObject.SetActive(false);
                _inside = false;
            }
        }

        // PORTED_RVA: 0x957741c
        private void FixedUpdate()
        {
            if (_inside && _guiMode == RenderMode.ScreenSpaceCamera)
            {
                OnScreenSpaceCamera();
            }
        }

        // PORTED_RVA: 0x95771b0
        public void OnScreenSpaceCamera()
        {
            Vector3 vector = _guiCamera.ScreenToViewportPoint(Input.mousePosition - new Vector3(xShift, YShift, 0f));
            Vector3 vector2 = _guiCamera.ViewportToWorldPoint(vector);
            width = _rectTransform.sizeDelta[0];
            height = _rectTransform.sizeDelta[1];
            Vector3 vector3 = _guiCamera.ViewportToWorldPoint(new Vector3(0f, 0f, 0f));
            Vector3 vector4 = _guiCamera.ViewportToWorldPoint(new Vector3(1f, 1f, 0f));
            float num = vector2.x + width / 2f;
            if (num > vector4.x)
            {
                Vector3 position = new Vector3(vector2.x - (num - vector4.x), vector.y, 0f);
                vector.x = _guiCamera.WorldToViewportPoint(position).x;
            }
            num = vector2.x - width / 2f;
            if (num < vector3.x)
            {
                Vector3 position2 = new Vector3(vector2.x + (vector3.x - num), vector.y, 0f);
                vector.x = _guiCamera.WorldToViewportPoint(position2).x;
            }
            num = vector2.y + height / 2f;
            if (num > vector4.y)
            {
                Vector3 position3 = new Vector3(vector.x, vector2.y - (height / 2f + 35f), 0f);
                vector.y = _guiCamera.WorldToViewportPoint(position3).y;
            }
            num = vector2.y - height / 2f;
            if (num < vector3.y)
            {
                Vector3 position4 = new Vector3(vector.x, vector2.y + (height / 2f + 35f), 0f);
                vector.y = _guiCamera.WorldToViewportPoint(position4).y;
            }
            transform.position = new Vector3(vector2.x, vector2.y, 0f);
            gameObject.SetActive(true);
            _inside = true;
        }

        // PORTED_RVA: 0x9577438
        public ToolTip()
        {
        }
    }
}
