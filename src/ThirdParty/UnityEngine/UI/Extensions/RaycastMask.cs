// PORTED_CLASS: UnityEngine.UI.Extensions.RaycastMask
namespace UnityEngine.UI.Extensions
{
    [RequireComponent(typeof(RectTransform))]
    [RequireComponent(typeof(Image))]
    [AddComponentMenu("UI/Extensions/Raycast Mask")]
    public class RaycastMask : MonoBehaviour, ICanvasRaycastFilter
    {
        private Image _image;
        private Sprite _sprite;

        // PORTED_RVA: 0x955e83c
        private void Start()
        {
            _image = GetComponent<Image>();
        }

        // PORTED_RVA: 0x955e894
        public bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
        {
            _sprite = _image.sprite;
            RectTransform rectTransform = (RectTransform)transform;
            Vector2 localPoint;
            RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform, sp, eventCamera, out localPoint);
            Vector2 vector = new Vector2(localPoint.x + rectTransform.pivot.x * rectTransform.rect.width, localPoint.y + rectTransform.pivot.y * rectTransform.rect.height);
            Rect textureRect = _sprite.textureRect;
            Rect rect = rectTransform.rect;
            int x = 0;
            int y = 0;
            if (_image.type == Image.Type.Sliced)
            {
                Vector4 border = _sprite.border;
                x = ((vector.x < border.x) ? Mathf.FloorToInt(textureRect.x + vector.x) : ((!(vector.x > rect.width - border.z)) ? Mathf.FloorToInt(textureRect.x + border.x + (vector.x - border.x) / (rect.width - border.x - border.z) * (textureRect.width - border.x - border.z)) : Mathf.FloorToInt(textureRect.x + textureRect.width - (rect.width - vector.x))));
                y = ((vector.y < border.y) ? Mathf.FloorToInt(textureRect.y + vector.y) : ((!(vector.y > rect.height - border.w)) ? Mathf.FloorToInt(textureRect.y + border.y + (vector.y - border.y) / (rect.height - border.y - border.w) * (textureRect.height - border.y - border.w)) : Mathf.FloorToInt(textureRect.y + textureRect.height - (rect.height - vector.y))));
            }
            else
            {
                x = Mathf.FloorToInt(textureRect.x + textureRect.width * vector.x / rect.width);
                y = Mathf.FloorToInt(textureRect.y + textureRect.height * vector.y / rect.height);
            }
            try
            {
                return _sprite.texture.GetPixel(x, y).a > 0f;
            }
            catch (UnityException)
            {
                Debug.LogWarning("Mask texture not readable, set your sprite to Texture Type 'Advanced' and check 'Read/Write Enabled'");
                Object.Destroy(this);
                return false;
            }
        }

        // PORTED_RVA: 0x955ef00
        public RaycastMask()
        {
        }
    }
}
