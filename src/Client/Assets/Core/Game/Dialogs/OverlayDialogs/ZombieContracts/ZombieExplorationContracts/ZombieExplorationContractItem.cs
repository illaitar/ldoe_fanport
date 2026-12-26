// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.ZombieContracts.ZombieExplorationContracts.ZombieExplorationContractItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.OverlayDialogs.ZombieContracts.ZombieCatchingContracts.Descriptions;
using Assets.Core.Manager;
using Assets.Core.Models.ZombieContracts.Descriptions;
using Assets.Core.Models.ZombieContracts.ZombieExplorationContracts;
using Extensions;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.ZombieContracts.ZombieExplorationContracts
{
    public class ZombieExplorationContractItem : ZombieContractItemBase<ZombieExplorationContractModel>
    {
        private bool _isSelected;

        // PORTED_RVA: 0x4f20a90
        public ZombieExplorationContractItem(
            GameManager manager,
            ZombieCatchingContractsDialogViewDescription description,
            ZombieContractItemContainer container,
            Selection<ZombieExplorationContractModel> selection,
            ZombieExplorationContractModel model)
            : base(manager, description, container, selection, model)
        {
        }

        // PORTED_RVA: 0x4f20b18
        public override void Init(string countResourceId, bool animate)
        {
            base.Init(countResourceId, animate);
            _container.RewardIconGo.SetSafeActive(true);
            _container.RewardIcon.sprite = _manager.LoadManager.GetSprite(_manager.References.InventoryStackViews[_view.RewardStackId].Sprite);
            _container.RewardClickController.AddOnTapAction(OnRewardClick);
        }

        // PORTED_RVA: 0x4f20c80
        protected override ZombieContractViewDescription GetViewDescription()
        {
            return _manager.References.ZombieExplorationContractsView[Model.GetDescription().Id];
        }

        // PORTED_RVA: 0x4f20d10
        protected override bool CheckCompleted()
        {
            return Model.Completed;
        }

        // PORTED_RVA: 0x4f20d58
        private void OnRewardClick(PointerEventData eventData, bool state)
        {
            if (_manager == null)
            {
                return;
            }

            if (state)
            {
                _manager.ModelView.TooltipModelView.ShowSimpleStackTooltip(
                    _view.RewardStackId,
                    _container.RewardClickController.CachedTransform.position,
                    Vector3.up * 25f);
            }
            else
            {
                _manager.ModelView.TooltipModelView.HideTooltip();
            }
        }

        // PORTED_RVA: 0x4f20eec
        public void Animate(bool forward, bool immediately, bool exploration)
        {
            float alphaDelay;
            if (exploration && !forward)
            {
                _container.LineAnimation.Delay = 4f;
                _container.AlphaAnimation.Delay = 4f;
                alphaDelay = 4.3f;
            }
            else
            {
                _container.LineAnimation.Delay = 0f;
                _container.AlphaAnimation.Delay = 0f;
                alphaDelay = 0.3f;
            }

            if (Model.Selected || _isSelected)
            {
                _isSelected = Model.Selected && forward;
                if (forward)
                {
                    _container.LineAnimation.Play(immediately);
                    return;
                }

                _container.LineAnimation.Delay += 0.3f;
                _container.LineAnimation.PlayInvert(immediately);
                return;
            }

            if (forward)
            {
                _container.AlphaAnimation.Play(immediately);
                return;
            }

            _container.AlphaAnimation.Delay = alphaDelay;
            _container.AlphaAnimation.PlayInvert(immediately);
        }

        // PORTED_RVA: 0x4f21044
        public override void UpdateContract(ZombieExplorationContractModel contractModel)
        {
            base.UpdateContract(contractModel);
            _container.Group.interactable = (contractModel == null || Model == contractModel) && !Model.Completed;
        }

        // PORTED_RVA: 0x4f210ec
        public override void Dispose()
        {
            base.Dispose();
            _isSelected = false;
            _container.RewardClickController.RemoveOnTapAction(OnRewardClick);
            _container.RewardClickController.Dispose();
        }
    }
}
