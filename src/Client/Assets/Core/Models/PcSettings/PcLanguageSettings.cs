// PORTED_CLASS: Assets.Core.Models.PcSettings.PcLanguageSettings
using Assets.Core.Manager;
using I2.Loc;

namespace Assets.Core.Models.PcSettings
{
    public class PcLanguageSettings
    {
        private readonly GameManager _manager;

        // PORTED_RVA: 0x5cbcaa0
        public PcLanguageSettings(GameManager manager)
        {
            _manager = manager;
        }

        // PORTED_RVA: 0x5cbcad0
        public void SetCurrentLanguage(string language)
        {
            LocalizationManager.CurrentLanguage = language;
            _manager.SyncGameManager.Models?.UpdateClanRegion(LocalizationManager.CurrentLanguageCode);
        }

        // PORTED_RVA: 0x5cbcb54
        public void ResetToDefaults()
        {
            LocalizationManager.CurrentLanguage = LocalizationManager.GetCurrentDeviceLanguage();
            _manager.SyncGameManager.Models?.UpdateClanRegion(LocalizationManager.CurrentLanguageCode);
        }

        // PORTED_RVA: 0x5cbcbd4
        public bool IsDefaultSettings()
        {
            return LocalizationManager.CurrentLanguage == LocalizationManager.GetCurrentDeviceLanguage();
        }
    }
}
