// PORTED_CLASS: Client.UI.Common.Rewards.CoopRewards.BaseCoopItemRewardController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using UnityEngine.EventSystems;
using Extensions;

namespace Client.UI.Common.Rewards.CoopRewards
{
    public abstract class BaseCoopItemRewardController : BaseCoreController, ICoopRewardInfoController, global::Common.ReactCore.IController
    {
        protected readonly GameManager _manager;
        protected readonly CoopEquipmentItemContainer _container;
        protected readonly TooltipModelView _tooltipModelView;

        // PORTED_RVA: 0x4a11990
        protected BaseCoopItemRewardController(GameManager manager, CoopEquipmentItemContainer container)
        {
            _manager = manager;
            _container = container;
            _tooltipModelView = _manager.ModelView.TooltipModelView;
        }

        // PORTED_RVA: 0x4a11a04
        protected override void OnActivate()
        {
            _container.RewardCell.Init(_manager, GetRewardInfo());
            _container.RewardCell.Draw();
            _container.RewardCell.SetTooltipEnableState(false);
            _container.Root.SetSafeActive(true);
            Attach();
        }

        // PORTED_RVA: 0x4a11b10
        protected override void OnDeactivate()
        {
            Detach();
            _container.RewardCell.Dispose();
            _tooltipModelView.HideTooltip();
            _container.Root.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4a11a80
        private void Attach()
        {
            _container.StackGuiClickController.AddOnTapAction(OnStackTap);
        }

        // PORTED_RVA: 0x4a11b68
        private void Detach()
        {
            _container.StackGuiClickController.RemoveOnTapAction(OnStackTap);
        }

        // PORTED_RVA: 0x4a11bf8
        private void OnStackTap(PointerEventData eventData, bool state)
        {
            if (state)
            {
                ShowTooltip();
            }
            else
            {
                _tooltipModelView.HideTooltip();
            }
        }

        protected abstract void ShowTooltip();
        protected abstract SingleRewardInfo GetRewardInfo();
    }
}
