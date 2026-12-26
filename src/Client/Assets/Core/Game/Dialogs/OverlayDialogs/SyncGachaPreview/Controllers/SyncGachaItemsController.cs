// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.SyncGachaPreview.Controllers.SyncGachaItemsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.OverlayDialogs.SyncGachaPreview.Views;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Client.Models.References;
using LdoeClient.Controllers;
using Models.Model.Gacha;
using Models.Model.InventoryItem;
using Models.RewardHelpers;
using Models.Rewards;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.SyncGachaPreview.Controllers
{
    public class SyncGachaItemsController : Controller
    {
        private readonly List<Controller> _itemControllers = new List<Controller>();

        // PORTED_RVA: 0x4f2a934
        public SyncGachaItemsController(GameManager gameManager, List<SyncGachaItemView> itemViews, IGachaDescription gacha, References references, TooltipModelView tooltip, LoadManager loadManager)
        {
            var gachaView = references.SyncGachaViewDescriptions[gacha.Id];
            var index = 0;

            foreach (var commonReward in gacha.CommonRewards)
            {
                var itemReward = RewardHelper.ExtractConcreteRewards<InventoryItemReward>(commonReward).FirstOrDefault();
                if (itemReward == null)
                {
                    continue;
                }

                var itemDescription = gameManager.SyncGameManager.UserEntityContext.References.Get<IInventoryItemDescription>("inventory_items")[itemReward.ItemId];
                _itemControllers.Add(new SyncGachaCommonItemController(itemViews[index], itemDescription, itemReward.Amount, tooltip, loadManager, references));
                index++;
            }

            foreach (var specialReward in gacha.SpecialRewards)
            {
                _itemControllers.Add(new SyncGachaSpecialRewardController(gameManager, itemViews[index], specialReward, tooltip, references, loadManager));
                index++;
            }

            foreach (var rarityGroup in gachaView.RarityGroups.Values)
            {
                foreach (var rewardIndex in rarityGroup.RewardsIndexes)
                {
                    itemViews[rewardIndex].SetRarity(rarityGroup.RarityState);
                }
            }
        }

        // PORTED_RVA: 0x4f2bfe8
        public override void Activate()
        {
            foreach (var itemController in _itemControllers)
            {
                itemController.Activate();
            }
        }

        // PORTED_RVA: 0x4f2c11c
        public override void Deactivate()
        {
            foreach (var itemController in _itemControllers)
            {
                itemController.Deactivate();
            }
        }
    }
}
