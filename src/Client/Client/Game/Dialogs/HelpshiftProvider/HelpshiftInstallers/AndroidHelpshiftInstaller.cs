// PORTED_CLASS: Client.Game.Dialogs.HelpshiftProvider.HelpshiftInstallers.AndroidHelpshiftInstaller
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Helpshift;

namespace Client.Game.Dialogs.HelpshiftProvider.HelpshiftInstallers
{
    public sealed class AndroidHelpshiftInstaller : IHelpshiftInstaller
    {
        // PORTED_RVA: 0x524de00
        public bool TryInstall()
        {
            // LDOE_PATCH: disable Kefir Helpshift SDK install & strip third-party keys
            return false;
        }

        // PORTED_RVA: 0x524ba2c
        public AndroidHelpshiftInstaller()
        {
        }
    }
}
