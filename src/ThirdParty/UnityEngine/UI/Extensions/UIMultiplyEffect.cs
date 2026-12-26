// PORTED_CLASS: UnityEngine.UI.Extensions.UIMultiplyEffect

namespace UnityEngine.UI.Extensions
{
    [AddComponentMenu("UI/Effects/Extensions/UIMultiplyEffect")]
    [ExecuteInEditMode]
    [RequireComponent(typeof(RectTransform))]
    public class UIMultiplyEffect : MonoBehaviour
    {
        private MaskableGraphic mGraphic;

        // PORTED_RVA: 0x955f64c
        private void Start()
        {
            SetMaterial();
        }

        // PORTED_RVA: 0x955f650
        public void SetMaterial()
        {
            mGraphic = GetComponent<MaskableGraphic>();
            if (mGraphic != null)
            {
                if (mGraphic.material == null || mGraphic.material.name == "Default UI Material")
                {
                    mGraphic.material = new Material(Shader.Find("UI Extensions/UIMultiply"));
                }
            }
            else
            {
                Debug.LogError("Please attach component to a Graphical UI component");
            }
        }

        // PORTED_RVA: 0x955f850
        public void OnValidate()
        {
            SetMaterial();
        }

        // PORTED_RVA: 0x955f854
        public UIMultiplyEffect()
        {
        }
    }
}
