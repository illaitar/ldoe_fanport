// PORTED_CLASS: Assets.Core.Game.Dialogs.Midseasons.ModalMidSeasonPremiumDialog.Logics.MidSeasonPanelAdditionalRewardsLogic
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Midseasons.ModalMidSeasonPremiumDialog.Containers;
using Assets.Core.Game.Shop.PackLogic;
using Assets.Core.Manager;
using Assets.Core.Models.Shop.Model;

namespace Assets.Core.Game.Dialogs.Midseasons.ModalMidSeasonPremiumDialog.Logics
{
    public class MidSeasonPanelAdditionalRewardsLogic : ShopPackLogic<MidSeasonPanelAdditionalRewardsLogicDescription, IMidSeasonPanelRewardsLogicContainer>
    {
        // PORTED_RVA: 0x4fc4120
        public MidSeasonPanelAdditionalRewardsLogic(
            GameManager manager,
            MidSeasonPanelAdditionalRewardsLogicDescription logicViewDescription,
            IMidSeasonPanelRewardsLogicContainer logicContainer,
            IShopPackModel packModel)
            : base(manager, logicViewDescription, logicContainer, packModel)
        {
        }

        // PORTED_RVA: 0x4fc4198
        protected override void OnInit()
        {
            List<(string, int)> rewards = new List<(string, int)>(_logicViewDescription.RewardsAmounts.Count);
            for (int i = 0; i < _logicViewDescription.RewardsAmounts.Count && i < _logicViewDescription.RewardsSpriteIds.Count; i++)
            {
                int amount = (int)_logicViewDescription.RewardsAmounts[i].Generate(_manager.Player);
                rewards.Add((_logicViewDescription.RewardsSpriteIds[i], amount));
            }

            _logicContainer.SetRewards(rewards);
        }

        // PORTED_RVA: 0x4fc44b0
        public override void Update()
        {
        }
    }
}
