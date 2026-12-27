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
            HelpshiftSdk instance = HelpshiftSdk.GetInstance();
            Dictionary<string, object> config = new Dictionary<string, object>();
            config.Add("screenOrientation", 11);
            config.Add("unityGameObject", "AnalyticsManager");
            instance.Install("kefirgames_platform_20170824074535725-e0b8058bc0e2a88", "kefirgames.helpshift.com", config);
            return true;
        }

        // PORTED_RVA: 0x524ba2c
        public AndroidHelpshiftInstaller()
        {
        }
    }
}
