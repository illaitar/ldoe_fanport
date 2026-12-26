// PORTED_CLASS: Assets.Core.Any.Sound.SoundPlayerTriggerController
using UnityEngine;

namespace Assets.Core.Any.Sound
{
    [RequireComponent(typeof(Collider))]
    public class SoundPlayerTriggerController : MonoBehaviour
    {
        private ISoundPlayerModificator _modificator;

        // PORTED_RVA: 0x5340de4
        public void Attach(ISoundPlayerModificator modificator)
        {
            _modificator = modificator;
        }

        // PORTED_RVA: 0x5340bb8
        public void Detach()
        {
            _modificator = null;
        }

        // PORTED_RVA: 0x5340dec
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("character_player"))
            {
                _modificator.Apply();
            }
        }

        // PORTED_RVA: 0x5340ec8
        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("character_player"))
            {
                _modificator.Cancel();
            }
        }

        // PORTED_RVA: 0x5340fa8
        public SoundPlayerTriggerController()
        {
        }
    }
}
