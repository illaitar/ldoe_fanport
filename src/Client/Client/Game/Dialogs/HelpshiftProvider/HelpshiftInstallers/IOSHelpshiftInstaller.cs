// PORTED_CLASS: Client.Game.Dialogs.HelpshiftProvider.HelpshiftInstallers.IOSHelpshiftInstaller
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Client.Game.Dialogs.HelpshiftProvider.HelpshiftInstallers
{
    public sealed class IOSHelpshiftInstaller : IHelpshiftInstaller
    {
        // PORTED_RVA: 0x524df68
        public bool TryInstall()
        {
            return false;
        }

        // PORTED_RVA: 0x524dfec
        private static bool IsCorrectDeviceVersion()
        {
            return false;
        }

        // PORTED_RVA: 0x524ba24
        public IOSHelpshiftInstaller()
        {
        }
    }
}
