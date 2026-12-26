// PORTED_CLASS: Client.UI.Common.Sounds.PlayableSoundComponent
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using UnityEngine;

namespace Client.UI.Common.Sounds
{
    public class PlayableSoundComponent : MonoBehaviour
    {
        private ISoundManager _soundManager;
        private string _soundName;
        private bool _inited;

        // PORTED_RVA: 0x48ef594
        public void Init(ISoundManager soundManager, string soundName)
        {
            _soundManager = soundManager;
            _soundName = soundName;
            _inited = true;
        }

        // PORTED_RVA: 0x48ef5d0
        public void Play()
        {
            if (_inited)
            {
                _soundManager.PlaySound(_soundName, true);
            }
        }

        // PORTED_RVA: 0x48ef69c
        public PlayableSoundComponent()
        {
        }
    }
}
