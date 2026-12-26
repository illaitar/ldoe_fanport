// PORTED_CLASS: Client.UI.Common.Rewards.CoopRewards.CoopSyncItemRewardController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.Sync;
using Models.Model.InventoryItem;
using UnityEngine;
using Extensions;

namespace Client.UI.Common.Rewards.CoopRewards
{
    public class CoopSyncItemRewardController : BaseCoopItemRewardController
    {
        private readonly int _count;
        private readonly int _itemId;
        private readonly IInventoryItemDescription _itemDescription;
        private readonly SyncInventoryItemViewDescription _itemViewDescription;

        // PORTED_RVA: 0x4a121fc
        public CoopSyncItemRewardController(GameManager manager, string itemId, int count, CoopEquipmentItemContainer container)
            : base(manager, container)
        {
            _itemDescription = _manager.SyncGameManager.UserEntityContext.References.Get<IInventoryItemDescription>("inventory_items")[itemId];
            _itemViewDescription = _manager.References.SyncInventoryItemViewDescriptions[_itemDescription.Id];
            _count = count;
        }

        // PORTED_RVA: 0x4a124e8
        protected override void OnActivate()
        {
            base.OnActivate();
            _container.PerkGO.SetSafeActive(_itemDescription.Stats.IsAnyAdditionalSpellExists);
            _container.DurabilityGO.SetSafeActive(_itemDescription.HasDurability);
            _container.RadiationGO.SetSafeActive(_itemViewDescription.IsShowRadiationIcon);
        }

        // PORTED_RVA: 0x4a126cc
        protected override SingleRewardInfo GetRewardInfo()
        {
            return new SingleRewardInfo(
                _itemDescription.Id,
                _itemViewDescription.Icon,
                _count,
                _itemViewDescription.Name,
                _itemViewDescription.Description);
        }

        // PORTED_RVA: 0x4a127e8
        protected override void ShowTooltip()
        {
            Transform transform = _container.StackGuiClickController.transform;
            Vector3 position = transform.position;
            Vector3 offset = Vector3.up * ((RectTransform)transform).rect.height * 0.5f;
            _tooltipModelView.ShowItemTooltip(_itemDescription, position, offset);
        }
    }
}
