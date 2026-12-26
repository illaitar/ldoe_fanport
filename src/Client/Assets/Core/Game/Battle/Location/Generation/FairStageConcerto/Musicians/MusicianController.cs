// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.Musicians.MusicianController
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.Musicians
{
    public class MusicianController : global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.Musicians.MusicianControllerBase
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Animator _animator;
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.Musicians.SoundStructure> _soundStructures;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.Musicians.SoundStructure _defaultSoundStructure;
        private static readonly int RitmBlend = global::UnityEngine.Animator.StringToHash("RitmBlend");
        private static readonly int Stop = global::UnityEngine.Animator.StringToHash("Stop");
        private global::System.Collections.Generic.IDictionary<string, global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.Musicians.SoundStructure> _soundStructuresDict;
        private global::UnityEngine.WaitForSeconds _waiter;
        private global::UnityEngine.Coroutine _playCoroutine;

        // PORTED_RVA: 0x4b6f0fc
        public override void Init()
        {
            _waiter = new WaitForSeconds(0.1f);
            _animator.SetLayerWeight(1, 0f);
            _soundStructuresDict = new Dictionary<string, SoundStructure>();
            foreach (SoundStructure soundStructure in _soundStructures)
            {
                _soundStructuresDict[soundStructure.TrackName] = soundStructure;
            }
        }

        // PORTED_RVA: 0x4b6f368
        public override void Play(global::Assets.Core.Manager.Audio.ISoundUnit sound)
        {
            StopPlaying();
            _playCoroutine = StartCoroutine(MusicianAnimation(sound));
        }

        // PORTED_RVA: 0x4b6f444
        public override void StopPlaying()
        {
            if (_playCoroutine == null)
            {
                return;
            }
            StopCoroutine(_playCoroutine);
            _playCoroutine = null;
            _animator.SetTrigger(Stop);
        }

        // PORTED_RVA: 0x4b6f3bc
        private global::System.Collections.IEnumerator MusicianAnimation(global::Assets.Core.Manager.Audio.ISoundUnit sound)
        {
            SoundStructure soundStructure = _soundStructuresDict.ContainsKey(sound.SoundClipId) ? _soundStructuresDict[sound.SoundClipId] : _defaultSoundStructure;
            string currentAnimation = soundStructure.GetAnimationKey(0f);
            _animator.SetTrigger(currentAnimation);
            float currentBlend = soundStructure.Curve.Evaluate(0f);
            _animator.SetFloat(RitmBlend, currentBlend);
            float soundLength = (float)sound.Length;
            float playTime = 0f;
            while (playTime < soundLength)
            {
                playTime = sound.Time;
                yield return _waiter;
                string animationKey = soundStructure.GetAnimationKey(playTime);
                if (animationKey != currentAnimation)
                {
                    currentAnimation = animationKey;
                    _animator.SetTrigger(currentAnimation);
                }
                float blend = soundStructure.Curve.Evaluate(playTime);
                if (Mathf.Abs(blend - currentBlend) >= 0.02f)
                {
                    currentBlend = blend;
                    _animator.SetFloat(RitmBlend, currentBlend);
                }
            }
            _animator.SetTrigger(Stop);
            _playCoroutine = null;
        }

        // PORTED_RVA: 0x4b6f510
        public override void Dispose()
        {
            StopPlaying();
        }

        // PORTED_RVA: 0x4b6f51c
        public MusicianController()
        {
        }
    }
}
