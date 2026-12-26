// PORTED_CLASS: UnityEngine.UI.Extensions.DropDownListButton

namespace UnityEngine.UI.Extensions
{
    [RequireComponent(typeof(RectTransform), typeof(Button))]
    public class DropDownListButton
    {
        public RectTransform rectTransform;

        public Button btn;

        public Text txt;

        public Image btnImg;

        public Image img;

        public GameObject gameobject;

        // PORTED_RVA: 0x9555f18
        public DropDownListButton(GameObject btnObj)
        {
            gameobject = btnObj;
            rectTransform = btnObj.GetComponent<RectTransform>();
            btnImg = btnObj.GetComponent<Image>();
            btn = btnObj.GetComponent<Button>();
            txt = rectTransform.Find("Text").GetComponent<Text>();
            img = rectTransform.Find("Image").GetComponent<Image>();
        }
    }
}
