// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.TrophyRoad.TrophyRoadRewardCellContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.UI.State;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.TrophyRoad
{
    public class TrophyRoadRewardCellContainer : RewardCellContainer
    {
        public StateElementBase Lock;
        public StateElementBase CellActiveState;

        // PORTED_RVA: 0x4f2a678
        public TrophyRoadRewardCellContainer()
        {
        }
    }
}
