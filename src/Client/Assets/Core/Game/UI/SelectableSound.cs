// PORTED_CLASS: Assets.Core.Game.UI.SelectableSound
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.UI
{
    public class SelectableSound : SelectableDispatcher
    {
        [SerializeField]
        private string _soundName;

        // PORTED_RVA: 0x47fde94
        // PORTED_RVA: 0x47fde9c
        public string SoundName
        {
            get => _soundName;
            set => _soundName = value;
        }

        // PORTED_RVA: 0x47fdea4
        protected override void OnClick()
        {
            GameManager.Instance.SoundManager.PlaySound(_soundName);
        }

        // PORTED_RVA: 0x47fdf18
        public SelectableSound()
        {
        }
    }
}
