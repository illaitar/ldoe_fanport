// PORTED_CLASS: UnityEngine.UI.Extensions.HoverTooltip
namespace UnityEngine.UI.Extensions
{
    public class HoverTooltip : MonoBehaviour
    {
        public int horizontalPadding;
        public int verticalPadding;
        public Text thisText;
        public HorizontalLayoutGroup hlG;
        public RectTransform bgImage;
        private Image bgImageSource;
        private bool firstUpdate;
        private bool inside;
        private RenderMode GUIMode;
        private Camera GUICamera;
        private Vector3 lowerLeft;
        private Vector3 upperRight;
        private float currentYScaleFactor;
        private float currentXScaleFactor;
        private float defaultYOffset;
        private float defaultXOffset;
        private float tooltipRealHeight;
        private float tooltipRealWidth;

        // PORTED_RVA: 0x95763dc
        private void Start()
        {
            GUICamera = GameObject.Find("GUICamera").GetComponent<Camera>();
            GUIMode = transform.parent.parent.GetComponent<Canvas>().renderMode;
            bgImageSource = bgImage.GetComponent<Image>();
            inside = false;
            HideTooltipVisibility();
            transform.parent.gameObject.SetActive(false);
        }

        // PORTED_RVA: 0x95765ec
        public void SetTooltip(string text)
        {
            NewTooltip();
            thisText.text = text;
            OnScreenSpaceCamera();
        }

        // PORTED_RVA: 0x9576ba4
        public void SetTooltip(string[] texts)
        {
            NewTooltip();
            string text = "";
            int num = 0;
            foreach (string text2 in texts)
            {
                text = ((num != 0) ? (text + "\n" + text2) : (text + text2));
                num++;
            }
            thisText.text = text;
            OnScreenSpaceCamera();
        }

        // PORTED_RVA: 0x9576c9c
        public void SetTooltip(string text, bool test)
        {
            NewTooltip();
            thisText.text = text;
            OnScreenSpaceCamera();
        }

        // PORTED_RVA: 0x957674c
        public void OnScreenSpaceCamera()
        {
            Vector3 vector = GUICamera.ScreenToViewportPoint(Input.mousePosition);
            float num = 0f;
            float num2 = GUICamera.ViewportToScreenPoint(vector).x + tooltipRealWidth * bgImage.pivot.x;
            if (num2 > upperRight.x)
            {
                float num3 = upperRight.x - num2;
                num = ((!((double)num3 > (double)defaultXOffset * 0.75)) ? (defaultXOffset - tooltipRealWidth * 2f) : num3);
                Vector3 position = new Vector3(GUICamera.ViewportToScreenPoint(vector).x + num, 0f, 0f);
                vector.x = GUICamera.ScreenToViewportPoint(position).x;
            }
            num2 = GUICamera.ViewportToScreenPoint(vector).x - tooltipRealWidth * bgImage.pivot.x;
            if (num2 < lowerLeft.x)
            {
                float num4 = lowerLeft.x - num2;
                num = ((!((double)num4 < (double)defaultXOffset * 0.75 - (double)tooltipRealWidth)) ? (tooltipRealWidth * 2f) : (0f - num4));
                Vector3 position2 = new Vector3(GUICamera.ViewportToScreenPoint(vector).x - num, 0f, 0f);
                vector.x = GUICamera.ScreenToViewportPoint(position2).x;
            }
            num2 = GUICamera.ViewportToScreenPoint(vector).y - (bgImage.sizeDelta.y * currentYScaleFactor * bgImage.pivot.y - tooltipRealHeight);
            if (num2 > upperRight.y)
            {
                float num5 = upperRight.y - num2;
                float num6 = bgImage.sizeDelta.y * currentYScaleFactor * bgImage.pivot.y;
                num = ((!((double)num5 > (double)defaultYOffset * 0.75)) ? (defaultYOffset - tooltipRealHeight * 2f) : num5);
                Vector3 position3 = new Vector3(vector.x, GUICamera.ViewportToScreenPoint(vector).y + num, 0f);
                vector.y = GUICamera.ScreenToViewportPoint(position3).y;
            }
            num2 = GUICamera.ViewportToScreenPoint(vector).y - bgImage.sizeDelta.y * currentYScaleFactor * bgImage.pivot.y;
            if (num2 < lowerLeft.y)
            {
                float num7 = lowerLeft.y - num2;
                float num8 = bgImage.sizeDelta.y * currentYScaleFactor * bgImage.pivot.y;
                num = ((!((double)num7 < (double)defaultYOffset * 0.75 - (double)tooltipRealHeight)) ? (tooltipRealHeight * 2f) : num7);
                Vector3 position4 = new Vector3(vector.x, GUICamera.ViewportToScreenPoint(vector).y + num, 0f);
                vector.y = GUICamera.ScreenToViewportPoint(position4).y;
            }
            transform.parent.transform.position = new Vector3(GUICamera.ViewportToWorldPoint(vector).x, GUICamera.ViewportToWorldPoint(vector).y, 0f);
            transform.parent.gameObject.SetActive(true);
            inside = true;
        }

        // PORTED_RVA: 0x9576ce0
        public void HideTooltip()
        {
            if (GUIMode == RenderMode.ScreenSpaceCamera && this != null)
            {
                transform.parent.gameObject.SetActive(false);
                inside = false;
                HideTooltipVisibility();
            }
        }

        // PORTED_RVA: 0x9576d9c
        private void Update()
        {
            LayoutInit();
            if (inside && GUIMode == RenderMode.ScreenSpaceCamera)
            {
                OnScreenSpaceCamera();
            }
        }

        // PORTED_RVA: 0x9576dd0
        private void LayoutInit()
        {
            if (firstUpdate)
            {
                firstUpdate = false;
                bgImage.sizeDelta = new Vector2(hlG.preferredWidth + (float)horizontalPadding, hlG.preferredHeight + (float)verticalPadding);
                defaultYOffset = bgImage.sizeDelta.y * currentYScaleFactor * bgImage.pivot.y;
                defaultXOffset = bgImage.sizeDelta.x * currentXScaleFactor * bgImage.pivot.x;
                tooltipRealHeight = bgImage.sizeDelta.y * currentYScaleFactor;
                tooltipRealWidth = bgImage.sizeDelta.x * currentXScaleFactor;
                ActivateTooltipVisibility();
            }
        }

        // PORTED_RVA: 0x9576630
        private void NewTooltip()
        {
            firstUpdate = true;
            lowerLeft = GUICamera.ViewportToScreenPoint(new Vector3(0f, 0f, 0f));
            upperRight = GUICamera.ViewportToScreenPoint(new Vector3(1f, 1f, 0f));
            currentYScaleFactor = (float)Screen.height / transform.root.GetComponent<CanvasScaler>().referenceResolution.y;
            currentXScaleFactor = (float)Screen.width / transform.root.GetComponent<CanvasScaler>().referenceResolution.x;
        }

        // PORTED_RVA: 0x9576f14
        public void ActivateTooltipVisibility()
        {
            Color color = thisText.color;
            thisText.color = new Color(color.r, color.g, color.b, 1f);
            bgImageSource.color = new Color(bgImageSource.color.r, bgImageSource.color.g, bgImageSource.color.b, 0.8f);
        }

        // PORTED_RVA: 0x9576524
        public void HideTooltipVisibility()
        {
            Color color = thisText.color;
            thisText.color = new Color(color.r, color.g, color.b, 0f);
            bgImageSource.color = new Color(bgImageSource.color.r, bgImageSource.color.g, bgImageSource.color.b, 0f);
        }

        // PORTED_RVA: 0x9576fe0
        public HoverTooltip()
        {
        }
    }
}
