// PORTED_CLASS: Assets.Core.Any.SplashAttackShaderController.SplashAttackShaderController
using UnityEngine;

namespace Assets.Core.Any.SplashAttackShaderController
{
    public class SplashAttackShaderController : MonoBehaviour
    {
        [Range(0f, 360f)]
        public float Angle;
        [Range(0f, 1f)]
        public float BorderWidth;
        [Range(0f, 1f)]
        public float BorderAlpha;
        [Range(0f, 1f)]
        public float OuterRadius;
        [Range(0f, 1f)]
        public float InnerRadius;
        [Range(0f, 3f)]
        public float AlphaMultiply;
        public Color Color;
        public int QueueShift;
        private MeshRenderer MR;
        private MaterialPropertyBlock _mpb;

        // PORTED_RVA: 0x533e014
        private void Awake()
        {
            _mpb = new MaterialPropertyBlock();
            MR = GetComponent<MeshRenderer>();
        }

        // PORTED_RVA: 0x533e0ac
        public void Update()
        {
            _mpb.SetFloat("_Angle", Angle);
            _mpb.SetFloat("_BorderWidth", BorderWidth * 0.1f);
            _mpb.SetFloat("_BorderAlpha", BorderAlpha);
            _mpb.SetFloat("_OuterRadius", OuterRadius * 0.5f);
            _mpb.SetFloat("_InnerRadius", InnerRadius * 0.5f);
            _mpb.SetFloat("_Multiply", AlphaMultiply);
            _mpb.SetColor("_Color", Color);
            MR.SetPropertyBlock(_mpb);
            MR.sortingOrder = QueueShift;
        }

        // PORTED_RVA: 0x533e258
        public SplashAttackShaderController()
        {
            Angle = 0.25f;
            BorderWidth = 0.005f;
            BorderAlpha = 1f;
            OuterRadius = 0.5f;
            Color = Color.white;
        }
    }
}
