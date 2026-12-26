// PORTED_CLASS: UnityEngine.UI.Extensions.ScrollRectLinker
namespace UnityEngine.UI.Extensions
{
    [RequireComponent(typeof(ScrollRect))]
    [AddComponentMenu("UI/Extensions/ScrollRectLinker")]
    public class ScrollRectLinker : MonoBehaviour
    {
        public bool clamp = true;

        [SerializeField]
        private ScrollRect controllingScrollRect;

        private ScrollRect scrollRect;

        // PORTED_RVA: 0x957ac88
        private void Awake()
        {
            scrollRect = GetComponent<ScrollRect>();
            if (controllingScrollRect != null)
            {
                controllingScrollRect.onValueChanged.AddListener(MirrorPos);
            }
        }

        // PORTED_RVA: 0x957adb4
        private void MirrorPos(Vector2 scrollPos)
        {
            if (clamp)
            {
                scrollRect.normalizedPosition = new Vector2(Mathf.Clamp01(scrollPos.x), Mathf.Clamp01(scrollPos.y));
            }
            else
            {
                scrollRect.normalizedPosition = scrollPos;
            }
        }

        // PORTED_RVA: 0x957ae08
        public ScrollRectLinker()
        {
        }
    }
}
