// PORTED_CLASS: Assets.Core.Game.Dialogs.Midseasons.CellsControllers.WeaponInventoryStackCellRewardView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.WeaponModules.View;
using Assets.Core.Models.WeaponSlots;
using Extensions;
using UnityEngine;

using Assets.Core.Game.Battle.Gui.Tooltip;

namespace Assets.Core.Game.Dialogs.Midseasons.CellsControllers
{
    public sealed class WeaponInventoryStackCellRewardView : InventoryStackCellRewardView
    {
        private readonly WeaponInventoryStack _weaponStack;

        // PORTED_RVA: 0x4fc61b4
        public WeaponInventoryStackCellRewardView(GameManager manager, CellRewardItemContainer container, WeaponInventoryStack weaponStack) : base(manager, container, weaponStack)
        {
            _weaponStack = weaponStack;
        }

        // PORTED_RVA: 0x4fc61e0
        protected override void OnDraw()
        {
            base.OnDraw();
            SetWeaponSlotsView(_weaponStack);
            SetTier(_weaponStack);
        }

        // PORTED_RVA: 0x4fc6208
        private void SetWeaponSlotsView(WeaponInventoryStack weaponInventoryStack)
        {
            string slotsText = string.Empty;
            WeaponModulesTooltipRarityViewDescription rarityTooltipDesc = _manager.References.WeaponModulesTooltipRarityViewDescription;
            int activeCount = 0;
            int hiddenCount = 0;
            foreach (KeyValuePair<string, WeaponSlot> pair in weaponInventoryStack.Slots)
            {
                WeaponSlot slot = pair.Value;
                if (slot.Description.DefaultModule != slot.CurrentModule.Id)
                {
                    string rarityId = _manager.References.WeaponModuleView[slot.CurrentModule.Id].Rarity;
                    WeaponModuleRarityViewDescription rarityView = rarityTooltipDesc.ViewDescriptions[rarityId];
                    slotsText += string.Format("<color=#{0}>{1}", ColorUtility.ToHtmlStringRGBA(rarityView.PointColor), '.');
                    activeCount++;
                }

                if (slot.Description.Hidden)
                {
                    hiddenCount++;
                }
            }

            int emptyCount = weaponInventoryStack.Description.Slots.Count - (activeCount + hiddenCount);
            if (emptyCount > 0)
            {
                slotsText = string.Concat("<color=#", ColorUtility.ToHtmlStringRGBA(rarityTooltipDesc.EmptyCellColor), ">", new string('.', emptyCount), slotsText);
            }

            _container.WeaponSlots.text = slotsText;
            _container.WeaponSlots.gameObject.SetSafeActive(true);
        }

        // PORTED_RVA: 0x4fc6894
        private void SetTier(WeaponInventoryStack weaponStack)
        {
            if (weaponStack.AdditionalData.ContainsKey("rarity_state"))
            {
                _container.TierState.State = weaponStack.AdditionalData.GetInt("rarity_state", 0);
            }
        }
    }
}
