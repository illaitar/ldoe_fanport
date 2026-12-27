// PORTED_CLASS: Assets.Core.Game.Dialogs.PcVersion.PcMainSettingsContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.PcVersion
{
    public class PcMainSettingsContainer : MonoBehaviour
    {
        public GraphicsSettingsContainer GraphicsSettingsContainer;
        public AudioSettingsContainer AudioSettingsContainer;
        public LanguageSettingsContainer LanguageSettingsContainer;
        public Button ResetToDefaultsButton;
        public CanvasGroup CanvasGroup;

        // PORTED_RVA: 0x4f0027c
        public PcMainSettingsContainer()
        {
        }
    }
}
