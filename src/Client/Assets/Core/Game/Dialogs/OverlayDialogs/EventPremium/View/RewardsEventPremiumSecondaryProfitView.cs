// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.View.RewardsEventPremiumSecondaryProfitView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Descriptions;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.View
{
    public class RewardsEventPremiumSecondaryProfitView : IEventPremiumSecondaryProfitView
    {
        private readonly RewardsEventPremiumSecondaryProfitDescription _description;

        // PORTED_RVA: 0x4f91a74
        public RewardsEventPremiumSecondaryProfitView(RewardsEventPremiumSecondaryProfitDescription description)
        {
            _description = description;
        }

        // PORTED_RVA: 0x4f91aa4
        public void Draw(GameManager manager, EventPremiumCardContainer container)
        {
            container.SetProfitRewardsLabel(_description.LabelTerm);
            IList<SingleRewardInfo> rewardInfos = _description.RewardsProvider.GetRewards(manager).ToList();
            int count = rewardInfos.Count;
            IReadOnlyList<RewardCell> cells = container.ProfitRewardCells;
            for (int i = 0; i < count; i++)
            {
                RewardCell cell = cells[i];
                SingleRewardInfo info = rewardInfos[i];
                if (!cell.InitedController)
                {
                    cell.Init(manager, info);
                }
                else
                {
                    cell.SetRewardInfo(info);
                }

                cell.Draw();
            }

            for (int i = count; i < cells.Count; i++)
            {
                cells[i].Hide();
            }
        }
    }
}
