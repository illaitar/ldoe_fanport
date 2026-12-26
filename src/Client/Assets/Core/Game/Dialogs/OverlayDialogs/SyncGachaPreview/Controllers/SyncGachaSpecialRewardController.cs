// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.SyncGachaPreview.Controllers.SyncGachaSpecialRewardController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Linq;
using Assets.Core.Game.Dialogs.OverlayDialogs.SyncGachaPreview.Views;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Sync.Controllers.Inventories;
using Client.Models.References;
using LdoeClient.Controllers;
using Models.Model.InventoryItem;
using Models.RewardHelpers;
using Models.Rewards;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.SyncGachaPreview.Controllers
{
    public class SyncGachaSpecialRewardController : Controller
    {
        private readonly Controller _iconController;
        private readonly ItemPerkController _perkController;

        // PORTED_RVA: 0x4f2ba80
        public SyncGachaSpecialRewardController(GameManager gameManager, SyncGachaItemView view, ISyncReward specialReward, TooltipModelView tooltip, References references, LoadManager loadManager)
        {
            var concreteReward = ExtractConcreteReward(specialReward);
            if (concreteReward == null)
            {
                return;
            }

            if (concreteReward is InventoryItemReward itemReward)
            {
                var itemDescription = gameManager.SyncGameManager.UserEntityContext.References.Get<IInventoryItemDescription>("inventory_items")[itemReward.ItemId];
                var itemViewDescription = references.SyncInventoryItemViewDescriptions[itemReward.ItemId];
                _iconController = new ItemCountController(view.ItemCountView, itemDescription, itemReward.Amount, loadManager, itemViewDescription, tooltip, false);
                _perkController = new ItemPerkController(view.ItemCountView, itemDescription);
            }
            else if (concreteReward is SkinReward skinReward)
            {
                _iconController = new SkinIconController(skinReward.RewardDescription.SkinGroup, skinReward.RewardDescription.Skin, view.ItemCountView, tooltip, references, loadManager);
            }
            else if (concreteReward is StallSkinReward stallSkinReward)
            {
                _iconController = new StallSkinIconController(stallSkinReward.StallSkin, view.ItemCountView, tooltip, references, loadManager);
            }
        }

        // PORTED_RVA: 0x4f2c250
        private ISyncReward ExtractConcreteReward(ISyncReward reward)
        {
            if (reward is InventoryItemReward || reward is SkinReward || reward is StallSkinReward)
            {
                return reward;
            }

            return RewardHelper.ExtractConcreteRewards<InventoryItemReward>(reward).FirstOrDefault();
        }

        // PORTED_RVA: 0x4f2c3f8
        public override void Activate()
        {
            _iconController.Activate();
            _perkController?.Activate();
        }

        // PORTED_RVA: 0x4f2c438
        public override void Deactivate()
        {
            _iconController.Deactivate();
            _perkController?.Deactivate();
        }
    }
}
