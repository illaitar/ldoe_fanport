// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Animations.AnimationGroupInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Linq;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Animations
{
    [global::System.Serializable]
    public struct AnimationGroupInfo
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Animations.AnimationLayer[] _layers;

        public float Length
        {
            // PORTED_RVA: 0x4f912dc
            get => _layers.Max(layer => layer.Length);
        }

        // PORTED_RVA: 0x4f913d8
        public void Play()
        {
            foreach (global::Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Animations.AnimationLayer layer in _layers)
            {
                layer.Play();
            }
        }
    }
}
