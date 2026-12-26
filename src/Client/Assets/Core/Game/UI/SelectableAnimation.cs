// PORTED_CLASS: Assets.Core.Game.UI.SelectableAnimation
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Assets.Core.Game.UI
{
    public class SelectableAnimation : SelectableDispatcher
    {
        [SerializeField]
        private Animation _animation;
        [SerializeField]
        private string _clipName;

        // PORTED_RVA: 0x47fdb9c
        // PORTED_RVA: 0x47fdba4
        public Animation Animation
        {
            get => _animation;
            set => _animation = value;
        }

        // PORTED_RVA: 0x47fdbac
        // PORTED_RVA: 0x47fdbb4
        public string ClipName
        {
            get => _clipName;
            set => _clipName = value;
        }

        // PORTED_RVA: 0x47fdbbc
        protected override void OnClick()
        {
            _animation.Play(_clipName);
        }

        // PORTED_RVA: 0x47fdbe0
        public SelectableAnimation()
        {
        }
    }
}
