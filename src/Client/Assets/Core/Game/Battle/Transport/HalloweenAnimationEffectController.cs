// PORTED_CLASS: Assets.Core.Game.Battle.Transport.HalloweenAnimationEffectController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport
{
    [global::UnityEngine.DisallowMultipleComponent]
    public sealed class HalloweenAnimationEffectController : global::Assets.Core.Game.Battle.Transport.VisualEffectController
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Animator _animator;
        private static readonly int _startTrigger;
        private static readonly int _endTrigger;

        // PORTED_RVA: 0x4a523a4
        static HalloweenAnimationEffectController()
        {
            _startTrigger = global::UnityEngine.Animator.StringToHash("StartFly");
            _endTrigger = global::UnityEngine.Animator.StringToHash("StopFly");
        }

        // PORTED_RVA: 0x4a52290
        protected override void OnInit()
        {
            _animator.SetTrigger(_startTrigger);
        }

        // PORTED_RVA: 0x4a52300
        protected override void OnDispose()
        {
            _animator.SetTrigger(_endTrigger);
        }

        // PORTED_RVA: 0x4a52370
        public void DisableObject()
        {
            CachedGo.SetActive(false);
        }

        // PORTED_RVA: 0x4a52394
        public HalloweenAnimationEffectController()
        {
        }
    }
}
