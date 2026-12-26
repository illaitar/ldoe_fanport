// PORTED_CLASS: UnityEngine.UI.Extensions.UIScreenEffect

namespace UnityEngine.UI.Extensions
{
    [AddComponentMenu("UI/Effects/Extensions/UIScreenEffect")]
    [ExecuteInEditMode]
    [RequireComponent(typeof(RectTransform))]
    public class UIScreenEffect : MonoBehaviour
    {
        private MaskableGraphic mGraphic;

        // PORTED_RVA: 0x955f85c
        private void Start()
        {
            SetMaterial();
        }

        // PORTED_RVA: 0x955f860
        public void SetMaterial()
        {
            mGraphic = GetComponent<MaskableGraphic>();
            if (mGraphic != null)
            {
                if (mGraphic.material == null || mGraphic.material.name == "Default UI Material")
                {
                    mGraphic.material = new Material(Shader.Find("UI Extensions/UIScreen"));
                }
            }
            else
            {
                Debug.LogError("Please attach component to a Graphical UI component");
            }
        }

        // PORTED_RVA: 0x955fa60
        public void OnValidate()
        {
            SetMaterial();
        }

        // PORTED_RVA: 0x955fa64
        public UIScreenEffect()
        {
        }
    }
}
