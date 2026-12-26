// PORTED_CLASS: UnityEngine.UI.Extensions.UIAdditiveEffect

namespace UnityEngine.UI.Extensions
{
    [AddComponentMenu("UI/Effects/Extensions/UIAdditiveEffect")]
    [ExecuteInEditMode]
    [RequireComponent(typeof(RectTransform))]
    public class UIAdditiveEffect : MonoBehaviour
    {
        private MaskableGraphic mGraphic;

        // PORTED_RVA: 0x955ef08
        private void Start()
        {
            SetMaterial();
        }

        // PORTED_RVA: 0x955ef0c
        public void SetMaterial()
        {
            mGraphic = GetComponent<MaskableGraphic>();
            if (mGraphic != null)
            {
                if (mGraphic.material == null || mGraphic.material.name == "Default UI Material")
                {
                    mGraphic.material = new Material(Shader.Find("UI Extensions/UIAdditive"));
                }
            }
            else
            {
                Debug.LogError("Please attach component to a Graphical UI component");
            }
        }

        // PORTED_RVA: 0x955f10c
        public void OnValidate()
        {
            SetMaterial();
        }

        // PORTED_RVA: 0x955f110
        public UIAdditiveEffect()
        {
        }
    }
}
