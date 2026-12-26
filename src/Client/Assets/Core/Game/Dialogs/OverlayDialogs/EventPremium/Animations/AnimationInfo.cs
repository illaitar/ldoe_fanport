// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Animations.AnimationInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Animations
{
    [global::System.Serializable]
    public struct AnimationInfo
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Any.Tween.TweenAnimation _animation;
        [global::UnityEngine.SerializeField]
        private bool _overrideMetadata;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Animations.AnimationMetadata _metadata;

        public global::Assets.Core.Any.Tween.TweenAnimation Animation
        {
            // PORTED_RVA: 0x4f92a34
            get => _animation;
        }

        public bool OverrideMetadata
        {
            // PORTED_RVA: 0x4f92a3c
            get => _overrideMetadata;
        }

        public global::Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Animations.AnimationMetadata Metadata
        {
            // PORTED_RVA: 0x4f92a44
            get => _metadata;
        }

        public float Length
        {
            // PORTED_RVA: 0x4f92a54
            get => _overrideMetadata ? _metadata.Delay + _metadata.Duration : 0f;
        }
    }
}
