// PORTED_CLASS: Assets.Core.Game.Dialogs.Companions.CompanionOpenAnalyticsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Common.ReactCore;

namespace Assets.Core.Game.Dialogs.Companions
{
    internal sealed class CompanionOpenAnalyticsController : IController
    {
        private readonly GameManager _manager;

        // PORTED_RVA: 0x5304af8
        public CompanionOpenAnalyticsController(GameManager manager)
        {
            _manager = manager;
        }

        // PORTED_RVA: 0x530884c
        public void Activate()
        {
            _manager.Player.Companions.Analytics.OpenWindow("companion");
        }

        // PORTED_RVA: 0x53088bc
        public void Deactivate()
        {
        }
    }
}
