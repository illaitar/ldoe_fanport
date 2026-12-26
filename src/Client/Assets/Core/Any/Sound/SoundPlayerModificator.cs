// PORTED_CLASS: Assets.Core.Any.Sound.SoundPlayerModificator
using Assets.Core.Manager.Audio;

namespace Assets.Core.Any.Sound
{
    public abstract class SoundPlayerModificator : ISoundPlayerModificator
    {
        protected readonly ISoundUnit _source;

        // PORTED_RVA: 0x5340bdc
        public SoundPlayerModificator(ISoundUnit source)
        {
            _source = source;
        }

        public abstract void Apply();
        public abstract void Cancel();
    }
}
