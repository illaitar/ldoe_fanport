// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SupportNpcContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class SupportNpcContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer
    {
        public global::UnityEngine.Transform SoundPosition;
        public string Sound;
        protected global::Assets.Core.Manager.Audio.ISoundUnit _sound;

        // PORTED_RVA: 0x4af1410
        public override void Init(global::Assets.Core.Manager.IViewContext viewContext)
        {
            ViewContext = viewContext;
            StopSound();
            _sound = ViewContext.SoundManager.PlaySound(Sound, SoundPosition);
        }

        // PORTED_RVA: 0x4af1578
        private void StopSound()
        {
            _sound?.Stop();
            _sound = null;
        }

        // PORTED_RVA: 0x4af1624
        public override void Dispose()
        {
            StopSound();
        }

        // PORTED_RVA: 0x4af1628
        public SupportNpcContainer()
        {
            Sound = "sounds_other_fire";
        }
    }
}
