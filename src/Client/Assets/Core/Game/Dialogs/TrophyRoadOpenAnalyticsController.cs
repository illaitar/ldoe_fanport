// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadOpenAnalyticsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Common.ReactCore;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class TrophyRoadOpenAnalyticsController : IController
    {
        private readonly GameManager _manager;
        private readonly string _dialogId;

        // PORTED_RVA: 0x4da90dc
        public TrophyRoadOpenAnalyticsController(GameManager manager, string dialogId)
        {
            _manager = manager;
            _dialogId = dialogId;
        }

        // PORTED_RVA: 0x4da9f4c
        public void Activate()
        {
            _manager.AnalyticsManager.CustomTrack(true, true, "trophy_road", "window_open", _dialogId);
        }

        // PORTED_RVA: 0x4da9f78
        public void Deactivate()
        {
        }
    }
}
