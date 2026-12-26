// PORTED_CLASS: Assets.Core.Any.Sound.SoundPlayerMuteModificator
using Assets.Core.Manager.Audio;

namespace Assets.Core.Any.Sound
{
    public class SoundPlayerMuteModificator : SoundPlayerModificator
    {
        private readonly float _fading;
        private float _volumeBeforeMute;

        // PORTED_RVA: 0x53408fc
        public SoundPlayerMuteModificator(ISoundUnit source, float fading) : base(source)
        {
            _fading = fading;
        }

        // PORTED_RVA: 0x5340c0c
        public override void Apply()
        {
            _volumeBeforeMute = _source.GetVolume();
            _source.SetVolumeFading(0f, _fading);
        }

        // PORTED_RVA: 0x5340d2c
        public override void Cancel()
        {
            _source.SetVolumeFading(_volumeBeforeMute, _fading);
        }
    }
}
