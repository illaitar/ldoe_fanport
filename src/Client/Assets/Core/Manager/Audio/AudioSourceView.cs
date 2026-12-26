// PORTED_CLASS: Assets.Core.Manager.Audio.AudioSourceView
using UnityEngine;

namespace Assets.Core.Manager.Audio
{
    public class AudioSourceView : MonoBehaviour
    {
        [SerializeField]
        private SoundSource _soundSource;

        // PORTED_RVA: 0x58bd924
        public ISoundSource SoundSource => _soundSource;

        // PORTED_RVA: 0x58bd92c
        public AudioSourceView()
        {
        }
    }
}
