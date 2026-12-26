// PORTED_CLASS: UnityEngine.UI.Extensions.PPIViewer

namespace UnityEngine.UI.Extensions
{
    [RequireComponent(typeof(Text))]
    [AddComponentMenu("UI/Extensions/PPIViewer")]
    public class PPIViewer : MonoBehaviour
    {
        private Text label;

        // PORTED_RVA: 0x9579a34
        private void Awake()
        {
            label = GetComponent<Text>();
        }

        // PORTED_RVA: 0x9579a8c
        private void Start()
        {
            if (label != null)
            {
                label.text = "PPI: " + Screen.dpi;
            }
        }

        // PORTED_RVA: 0x9579b64
        public PPIViewer()
        {
        }
    }
}
