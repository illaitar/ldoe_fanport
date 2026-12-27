// PORTED_CLASS: Assets.Core.Game.Dialogs.Midseasons.CellsControllers.ResourceCellView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Manager;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Midseasons.CellsControllers
{
    public abstract class ResourceCellView : BaseRewardCellView<CellRewardItemContainer>, ITooltipListener
    {
        // PORTED_RVA: 0x4fc5b8c
        protected ResourceCellView(GameManager manager, CellRewardItemContainer container) : base(manager, container)
        {
        }

        // PORTED_RVA: 0x4fc5c0c
        protected override void OnDraw()
        {
            _container.Root.SetSafeActive(true);
            if (_container.WeaponSlots != null)
            {
                _container.WeaponSlots.gameObject.SetSafeActive(false);
            }

            if (_container.TierState != null)
            {
                _container.TierState.State = 0;
            }

            SetIcon(GetResourceViewDescription().Icon);
            SetAmount(GetResourceAmount());
        }

        // PORTED_RVA: 0x4fc5d58
        private void SetAmount(double resourceAmount)
        {
            _container.Amount.gameObject.SetSafeActive(true);
            _container.Amount.text = ((int)resourceAmount).ToString();
        }

        // PORTED_RVA: 0x4fc5de8
        public void ShowTooltip()
        {
            ResourceViewDescription resourceView = GetResourceViewDescription();
            Vector3 position = _container.Icon.rectTransform.position;
            Vector3 offset = Vector3.up * _container.Icon.rectTransform.rect.height * 0.5f;
            _manager.ModelView.TooltipModelView.ShowTooltip(resourceView.Name, resourceView.Description, position, offset);
        }

        // PORTED_RVA: 0x4fc5f6c
        public void HideTooltip()
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        protected abstract ResourceViewDescription GetResourceViewDescription();
        protected abstract double GetResourceAmount();
    }
}
