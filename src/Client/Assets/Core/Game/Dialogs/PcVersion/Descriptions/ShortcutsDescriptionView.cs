// PORTED_CLASS: Assets.Core.Game.Dialogs.PcVersion.Descriptions.ShortcutsDescriptionView
namespace Assets.Core.Game.Dialogs.PcVersion.Descriptions
{
    public readonly struct ShortcutsDescriptionView
    {
        public string IsEnabledDescription { get; }
        public bool IsEnabled { get; }

        // PORTED_RVA: 0x4f04024
        public ShortcutsDescriptionView(string isEnabledDescription, bool isEnabled)
        {
            IsEnabledDescription = isEnabledDescription;
            IsEnabled = isEnabled;
        }
    }
}
