// PORTED_CLASS: Assets.Core.Game.Dialogs.PcVersion.AudioSettingsContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.PcVersion
{
    public class AudioSettingsContainer : MonoBehaviour
    {
        public Slider MusicVolumeSlider;
        public Slider SoundVolumeSlider;
        public CustomText MusicVolumePercentage;
        public CustomText SoundVolumePercentage;

        // PORTED_RVA: 0x4efe3c4
        public AudioSettingsContainer()
        {
        }
    }
}
