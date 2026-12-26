// PORTED_CLASS: UnityEngine.UI.Extensions.ExampleSelectable

namespace UnityEngine.UI.Extensions
{
    public class ExampleSelectable : MonoBehaviour, IBoxSelectable
    {
        private bool _selected;

        private bool _preSelected;

        private SpriteRenderer spriteRenderer;

        private Image image;

        private Text text;

        public bool selected
        {
            // PORTED_RVA: 0x9573934
            get => _selected;
            // PORTED_RVA: 0x957393c
            set => _selected = value;
        }

        public bool preSelected
        {
            // PORTED_RVA: 0x9573944
            get => _preSelected;
            // PORTED_RVA: 0x957394c
            set => _preSelected = value;
        }

        Transform IBoxSelectable.transform
        {
            // PORTED_RVA: 0x9573c4c
            get => transform;
        }

        // PORTED_RVA: 0x9573954
        private void Start()
        {
            spriteRenderer = transform.GetComponent<SpriteRenderer>();
            image = transform.GetComponent<Image>();
            text = transform.GetComponent<Text>();
        }

        // PORTED_RVA: 0x9573a34
        private void Update()
        {
            Color color = Color.white;
            if (preSelected)
            {
                color = Color.yellow;
            }
            if (selected)
            {
                color = Color.green;
            }
            if ((bool)spriteRenderer)
            {
                spriteRenderer.color = color;
            }
            else if ((bool)text)
            {
                text.color = color;
            }
            else if ((bool)image)
            {
                image.color = color;
            }
            else if ((bool)GetComponent<Renderer>())
            {
                GetComponent<Renderer>().material.color = color;
            }
        }

        // PORTED_RVA: 0x9573c44
        public ExampleSelectable()
        {
        }
    }
}
