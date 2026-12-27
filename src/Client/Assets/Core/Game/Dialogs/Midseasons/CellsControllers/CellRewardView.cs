// PORTED_CLASS: Assets.Core.Game.Dialogs.Midseasons.CellsControllers.CellRewardView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Linq;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;
using Models.Model.InventoryItem;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Midseasons.CellsControllers
{
    public class CellRewardView : BaseRewardCellView<CellRewardItemContainer>, ITooltipListener
    {
        private SingleRewardInfo _singleRewardInfo;

        // PORTED_RVA: 0x4fc4c2c
        public CellRewardView(GameManager manager, CellRewardItemContainer container, IReward reward) : base(manager, container)
        {
            _singleRewardInfo = reward.GetInfo(manager).FirstOrDefault();
        }

        // PORTED_RVA: 0x4fc4cdc
        protected override void OnDraw()
        {
            _container.Root.SetSafeActive(true);
            _container.WeaponSlots.gameObject.SetSafeActive(false);
            _container.TierState.State = _singleRewardInfo.Rarity;
            SetAmount(_singleRewardInfo);
            SetIcon(_singleRewardInfo.SpriteId);
        }

        // PORTED_RVA: 0x4fc4da4
        private void SetAmount(SingleRewardInfo rewardInfo)
        {
            double amount = rewardInfo.Amount;
            _container.Amount.gameObject.SetSafeActive(amount > 1.0);
            if (amount > 1.0)
            {
                _container.Amount.text = amount.ToString();
            }
        }

        // PORTED_RVA: 0x4fc4e38
        public void ShowTooltip()
        {
            if (_singleRewardInfo == null)
            {
                return;
            }

            Vector3 position = _container.Icon.rectTransform.position;
            Vector3 offset = Vector3.up * _container.Icon.rectTransform.rect.height * 0.5f;
            if (_singleRewardInfo.IsSync)
            {
                IInventoryItemDescription itemDescription = _manager.SyncGameManager.UserEntityContext.References.Get<IInventoryItemDescription>("inventory_items")[_singleRewardInfo.Id];
                _manager.ModelView.TooltipModelView.ShowItemTooltip(itemDescription, position, offset);
            }
            else
            {
                _manager.ModelView.TooltipModelView.ShowStackOrPlainTooltip(_singleRewardInfo, position, offset);
            }
        }

        // PORTED_RVA: 0x4fc52f4
        public void HideTooltip()
        {
            if (_singleRewardInfo == null)
            {
                return;
            }

            _manager.ModelView.TooltipModelView.HideTooltip();
        }
    }
}
