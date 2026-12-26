// PORTED_CLASS: UnityEngine.UI.Extensions.UILinearDodgeEffect

namespace UnityEngine.UI.Extensions
{
    [AddComponentMenu("UI/Effects/Extensions/UILinearDodgeEffect")]
    [ExecuteInEditMode]
    [RequireComponent(typeof(RectTransform))]
    public class UILinearDodgeEffect : MonoBehaviour
    {
        private MaskableGraphic mGraphic;

        // PORTED_RVA: 0x955f43c
        private void Start()
        {
            SetMaterial();
        }

        // PORTED_RVA: 0x955f440
        public void SetMaterial()
        {
            mGraphic = GetComponent<MaskableGraphic>();
            if (mGraphic != null)
            {
                if (mGraphic.material == null || mGraphic.material.name == "Default UI Material")
                {
                    mGraphic.material = new Material(Shader.Find("UI Extensions/UILinearDodge"));
                }
            }
            else
            {
                Debug.LogError("Please attach component to a Graphical UI component");
            }
        }

        // PORTED_RVA: 0x955f640
        public void OnValidate()
        {
            SetMaterial();
        }

        // PORTED_RVA: 0x955f644
        public UILinearDodgeEffect()
        {
        }
    }
}
