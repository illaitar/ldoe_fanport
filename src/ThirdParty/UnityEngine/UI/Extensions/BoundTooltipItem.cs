// PORTED_CLASS: UnityEngine.UI.Extensions.BoundTooltipItem
#pragma warning disable 0618

namespace UnityEngine.UI.Extensions
{
    [AddComponentMenu("UI/Extensions/Bound Tooltip/Tooltip Item")]
    public class BoundTooltipItem : MonoBehaviour
    {
        public Text TooltipText;

        public Vector3 ToolTipOffset;

        private static BoundTooltipItem instance;

        public bool IsActive
        {
            // PORTED_RVA: 0x9576028
            get => gameObject.activeSelf;
        }

        public static BoundTooltipItem Instance
        {
            // PORTED_RVA: 0x9576204
            get
            {
                if (instance == null)
                {
                    instance = FindObjectOfType<BoundTooltipItem>();
                }
                return instance;
            }
        }

        // PORTED_RVA: 0x9576048
        private void Awake()
        {
            instance = this;
            if (!TooltipText)
            {
                TooltipText = GetComponentInChildren<Text>();
            }
            HideTooltip();
        }

        // PORTED_RVA: 0x9576140
        public void ShowTooltip(string text, Vector3 pos)
        {
            if (TooltipText.text != text)
            {
                TooltipText.text = text;
            }
            transform.position = pos + ToolTipOffset;
            gameObject.SetActive(true);
        }

        // PORTED_RVA: 0x957611c
        public void HideTooltip()
        {
            gameObject.SetActive(false);
        }

        // PORTED_RVA: 0x95762d8
        public BoundTooltipItem()
        {
        }
    }
}
