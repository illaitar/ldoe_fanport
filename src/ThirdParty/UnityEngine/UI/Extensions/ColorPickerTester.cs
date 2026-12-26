// PORTED_CLASS: UnityEngine.UI.Extensions.ColorPickerTester

namespace UnityEngine.UI.Extensions
{
    public class ColorPickerTester : MonoBehaviour
    {
        public Renderer pickerRenderer;

        public HSVPicker picker;

        // PORTED_RVA: 0x9562924
        private void Awake()
        {
            pickerRenderer = GetComponent<Renderer>();
        }

        // PORTED_RVA: 0x956297c
        // PORTED_RVA: 0x9562a28
        private void Start()
        {
            picker.onValueChanged.AddListener(color =>
            {
                pickerRenderer.material.color = color;
            });
        }

        // PORTED_RVA: 0x9562a20
        public ColorPickerTester()
        {
        }
    }
}
