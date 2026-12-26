// PORTED_CLASS: Assets.Core.Game.UI.State.StateCanvasScalerPcVersion
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Manager;

namespace Assets.Core.Game.UI.State
{
    public class StateCanvasScalerPcVersion : StateCanvasScalerBase
    {
        // PORTED_RVA: 0x47ff508
        private void Awake()
        {
            if (Platform.CurrentLdoePlatform == LdoePlatform.Pc)
            {
                State = Platform.CurrentLdoePlatform == LdoePlatform.Pc ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x47ff5ac
        public StateCanvasScalerPcVersion()
        {
        }
    }
}
