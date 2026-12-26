// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Motorcycle.Dynamic.SnowBikeAnimationController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Motorcycle.Dynamic
{
    public sealed class SnowBikeAnimationController : global::Assets.Core.Game.Battle.Transport.Motorcycle.Dynamic.DynamicMotorcycleAnimationController
    {
        [global::UnityEngine.HeaderAttribute("Track")]
        public global::UnityEngine.Renderer TrackRendererFront;
        public global::UnityEngine.WheelCollider TrackWheelColliderFront;
        public global::UnityEngine.Renderer TrackRendererBack;
        public global::UnityEngine.WheelCollider TrackWheelColliderBack;
        private global::UnityEngine.MaterialPropertyBlock _materialPropertyBlockFront;
        private float _trackOffsetFront;
        private global::UnityEngine.MaterialPropertyBlock _materialPropertyBlockBack;
        private float _trackOffsetBack;
        private static readonly int MainTexSt;

        // PORTED_RVA: 0x4a65324
        protected override void OnInit()
        {
            base.OnInit();
            _materialPropertyBlockFront = new global::UnityEngine.MaterialPropertyBlock();
            _materialPropertyBlockBack = new global::UnityEngine.MaterialPropertyBlock();
        }

        // PORTED_RVA: 0x4a653b0
        protected override void OnUpdateAnimation()
        {
            base.OnUpdateAnimation();
            UpdateTrack();
        }

        // PORTED_RVA: 0x4a653c8
        private void UpdateTrack()
        {
            if (TrackRendererFront != null && TrackWheelColliderFront != null)
            {
                _trackOffsetFront += TrackWheelColliderFront.rpm * 0.0015f;
                if (_trackOffsetFront > 1f)
                {
                    _trackOffsetFront -= 1f;
                }

                if (_trackOffsetFront < 0f)
                {
                    _trackOffsetFront += 1f;
                }

                _materialPropertyBlockFront.SetVector(MainTexSt, new global::UnityEngine.Vector4(1f, 1f, 0f, _trackOffsetFront));
                TrackRendererFront.SetPropertyBlock(_materialPropertyBlockFront);
            }

            if (TrackRendererBack != null && TrackWheelColliderBack != null)
            {
                _trackOffsetBack += TrackWheelColliderBack.rpm * 0.0015f;
                if (_trackOffsetBack > 1f)
                {
                    _trackOffsetBack -= 1f;
                }

                if (_trackOffsetBack < 0f)
                {
                    _trackOffsetBack += 1f;
                }

                _materialPropertyBlockBack.SetVector(MainTexSt, new global::UnityEngine.Vector4(1f, 1f, 0f, -_trackOffsetBack));
                TrackRendererBack.SetPropertyBlock(_materialPropertyBlockBack);
            }
        }

        // PORTED_RVA: 0x4a65624
        public SnowBikeAnimationController()
        {
        }

        // PORTED_RVA: 0x4a6563c
        static SnowBikeAnimationController()
        {
            MainTexSt = global::UnityEngine.Shader.PropertyToID("_MainTex_ST");
        }
    }
}
