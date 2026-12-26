// PORTED_CLASS: UnityEngine.UI.Extensions.UISoftAdditiveEffect

namespace UnityEngine.UI.Extensions
{
    [AddComponentMenu("UI/Effects/Extensions/UISoftAdditiveEffect")]
    [ExecuteInEditMode]
    [RequireComponent(typeof(RectTransform))]
    public class UISoftAdditiveEffect : MonoBehaviour
    {
        private MaskableGraphic mGraphic;

        // PORTED_RVA: 0x955fa6c
        private void Start()
        {
            SetMaterial();
        }

        // PORTED_RVA: 0x955fa70
        public void SetMaterial()
        {
            mGraphic = GetComponent<MaskableGraphic>();
            if (mGraphic != null)
            {
                if (mGraphic.material == null || mGraphic.material.name == "Default UI Material")
                {
                    mGraphic.material = new Material(Shader.Find("UI Extensions/UISoftAdditive"));
                }
            }
            else
            {
                Debug.LogError("Please attach component to a Graphical UI component");
            }
        }

        // PORTED_RVA: 0x955fc70
        public void OnValidate()
        {
            SetMaterial();
        }

        // PORTED_RVA: 0x955fc74
        public UISoftAdditiveEffect()
        {
        }
    }
}
