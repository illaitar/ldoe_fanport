// PORTED_CLASS: Assets.Core.Game.Dialogs.Midseasons.CellsControllers.InventoryStackCellRewardView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Midseasons.CellsControllers
{
    public class InventoryStackCellRewardView : BaseRewardCellView<CellRewardItemContainer>, ITooltipListener
    {
        private readonly IInventoryStack _stack;

        // PORTED_RVA: 0x4fc5568
        public InventoryStackCellRewardView(GameManager manager, CellRewardItemContainer container, IInventoryStack stack) : base(manager, container)
        {
            _stack = stack;
        }

        // PORTED_RVA: 0x4fc55e4
        protected override void OnDraw()
        {
            _container.Root.SetSafeActive(true);
            _container.WeaponSlots.gameObject.SetSafeActive(false);
            _container.TierState.State = _stack.AdditionalData.GetInt("rarity_state", 0);
            SetAmount(_stack);
            SetIcon(_manager.References.InventoryStackViews[_stack.Id].GetSprite(_stack));
        }

        // PORTED_RVA: 0x4fc57fc
        private void SetAmount(IInventoryStack stack)
        {
            int count = stack.GetAmount();
            _container.Amount.gameObject.SetSafeActive(count > 1);
            if (count > 1)
            {
                _container.Amount.text = count.ToString();
            }
        }

        // PORTED_RVA: 0x4fc5914
        public void ShowTooltip()
        {
            if (_stack == null)
            {
                return;
            }

            Vector3 position = _container.Icon.rectTransform.position;
            Vector3 offset = Vector3.up * _container.Icon.rectTransform.rect.height * 0.5f;
            _manager.ModelView.TooltipModelView.ShowStackTooltipByTag(_stack, position, offset);
        }

        // PORTED_RVA: 0x4fc5a98
        public void HideTooltip()
        {
            if (_stack == null)
            {
                return;
            }

            _manager.ModelView.TooltipModelView.HideTooltip();
        }
    }
}
