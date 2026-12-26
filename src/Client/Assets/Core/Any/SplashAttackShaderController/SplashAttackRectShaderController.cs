// PORTED_CLASS: Assets.Core.Any.SplashAttackShaderController.SplashAttackRectShaderController
using UnityEngine;

namespace Assets.Core.Any.SplashAttackShaderController
{
    public class SplashAttackRectShaderController : MonoBehaviour
    {
        [Range(0f, 1f)]
        public float Width;
        [Range(0f, 10f)]
        public float Length;
        [Range(0f, 1f)]
        public float BorderWidth;
        [Range(0f, 1f)]
        public float BorderAlpha;
        public Color Color;
        public int QueueShift;
        private MeshRenderer MR;
        private MaterialPropertyBlock _mpb;

        // PORTED_RVA: 0x533de24
        private void Awake()
        {
            _mpb = new MaterialPropertyBlock();
            MR = GetComponent<MeshRenderer>();
        }

        // PORTED_RVA: 0x533debc
        public void Update()
        {
            _mpb.SetFloat("_BorderWidth", BorderWidth);
            _mpb.SetFloat("_BorderAlpha", BorderAlpha);
            _mpb.SetFloat("_Length", Length);
            _mpb.SetFloat("_Width", Width);
            _mpb.SetColor("_Color", Color);
            MR.SetPropertyBlock(_mpb);
            MR.sortingOrder = QueueShift;
        }

        // PORTED_RVA: 0x533dff0
        public SplashAttackRectShaderController()
        {
            Width = 0.25f;
            BorderWidth = 0.5f;
            BorderAlpha = 0.5f;
            Color = Color.white;
        }
    }
}
