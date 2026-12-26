// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Motorcycle.SnowBikeSoundController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Motorcycle
{
    public class SnowBikeSoundController : global::Assets.Core.Game.Battle.Transport.Motorcycle.TransportSoundController
    {
        // PORTED_RVA: 0x4a5eef8
        protected override void PlayBrakingSound()
        {
            _currentSound?.Stop(FadeTimeSeconds);
            _currentSound = _gameManager.SoundManager.PlaySound(_soundDescription.BrakingSound, _soundSourceTransform, FadeTimeSeconds);
            StartCoroutine(DelayedPlayBrakeSound());
        }

        // PORTED_RVA: 0x4a5f008
        private global::System.Collections.IEnumerator DelayedPlayBrakeSound()
        {
            yield return new global::UnityEngine.WaitForSeconds((float)_currentSound.Length - FadeTimeSeconds);
            _currentSound?.Stop(FadeTimeSeconds);
            _currentSound = _gameManager.SoundManager.PlaySound(_soundDescription.TransportIdleSound, _soundSourceTransform, FadeTimeSeconds);
        }

        // PORTED_RVA: 0x4a5f09c
        public SnowBikeSoundController()
        {
        }
    }
}
