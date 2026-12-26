// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.BaitLyingObjectContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class BaitLyingObjectContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationSbyteDataItemObjectContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Animator Animator;
        [global::UnityEngine.SpaceAttribute]
        public string SoundId;
        private bool _isPlaying;
        private global::Assets.Core.Manager.Audio.ISoundUnit _sound;
        private readonly int _startKey;
        private readonly int _stopKey;

        // PORTED_RVA: 0x4aea90c
        public void InitLocationSbyteDataItem(sbyte value)
        {
        }

        // PORTED_RVA: 0x4aea910
        public void UpdateLocationSbyteDataItem(sbyte oldValue, sbyte newValue)
        {
            if (oldValue != newValue && _isPlaying != (newValue > 0))
            {
                _isPlaying = newValue > 0;
                if (_isPlaying)
                {
                    Play();
                }
                else
                {
                    Stop();
                }
            }
        }

        // PORTED_RVA: 0x4aea94c
        private void Play()
        {
            Animator.SetTrigger(_startKey);
            if (!string.IsNullOrEmpty(SoundId))
            {
                _sound = ViewContext.SoundManager.PlaySound(SoundId);
            }
        }

        // PORTED_RVA: 0x4aeaab0
        private void Stop()
        {
            Animator.SetTrigger(_stopKey);
            _sound?.Stop();
        }

        // PORTED_RVA: 0x4aeab70
        public BaitLyingObjectContainer()
        {
            _startKey = global::UnityEngine.Animator.StringToHash("Start");
            _stopKey = global::UnityEngine.Animator.StringToHash("Stop");
        }
    }
}
