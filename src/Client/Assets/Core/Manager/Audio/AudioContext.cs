// PORTED_CLASS: Assets.Core.Manager.Audio.AudioContext
using Assets.Core.Models.Audio;
using UnityEngine;
using UnityEngine.Audio;

namespace Assets.Core.Manager.Audio
{
    public class AudioContext : MonoBehaviour
    {
        [SerializeField]
        private AudioMixerGroup _outputAudioMixerGroup;
        [SerializeField]
        private AudioSourcePoolView _pool;
        private GameManager _gameManager;
        private AnimationCurve _loudAnimationCurve;
        private float _loudMaxDistance = 20f;
        private AnimationCurve _quietAnimationCurve;
        private float _quietMaxDistance = 10f;
        private AudioViews _audioViews;

        // PORTED_RVA: 0x58bc920
        public LoadManager LoadManager { get; private set; }

        // PORTED_RVA: 0x58ba988
        public AudioViews AudioViews => _audioViews ?? (_audioViews = _gameManager.References.AudioViews);

        // PORTED_RVA: 0x58bccf4
        public AudioMixerGroup OutputAudioMixerGroup => _outputAudioMixerGroup;

        // PORTED_RVA: 0x58bccfc
        public AudioSourcePoolView Pool => _pool;

        // PORTED_RVA: 0x58bcd04
        public AnimationCurve LoudAnimationCurve => _loudAnimationCurve;

        // PORTED_RVA: 0x58bcd0c
        public float LoudMaxDistance => _loudMaxDistance;

        // PORTED_RVA: 0x58bcd14
        public AnimationCurve QuietAnimationCurve => _quietAnimationCurve;

        // PORTED_RVA: 0x58bcd1c
        public float QuietMaxDistance => _quietMaxDistance;

        // PORTED_RVA: 0x58bc930
        public void Init(GameManager gameManager)
        {
            _gameManager = gameManager;
            LoadManager = _gameManager.LoadManager;
            _loudAnimationCurve = new AnimationCurve();
            _loudAnimationCurve.AddKey(0f, 1f);
            _loudAnimationCurve.AddKey(0.2812697f, 0.9154363f);
            _loudAnimationCurve.AddKey(0.771373f, 0.07859666f);
            _loudAnimationCurve.AddKey(1f, 0f);
            _quietAnimationCurve = new AnimationCurve();
            _quietAnimationCurve.AddKey(0f, 1f);
            _quietAnimationCurve.AddKey(0.1669145f, 0.9261854f);
            _quietAnimationCurve.AddKey(0.5511072f, 0.2189305f);
            _quietAnimationCurve.AddKey(0.7786723f, 0.03918298f);
            _quietAnimationCurve.AddKey(1f, 0f);
            _pool.Init();
        }

        // PORTED_RVA: 0x58bcd24
        public void Dispose()
        {
            _pool.Dispose();
        }

        // PORTED_RVA: 0x58bcea4
        public AudioContext()
        {
        }
    }
}
