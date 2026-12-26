// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.StackControllers.WeaponTimeStackController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.StackControllers
{
    public class WeaponTimeStackController : WeaponStackController
    {
        private readonly double _time;
        private readonly WeaponTimeInventoryStack _timeStack;

        // PORTED_RVA: 0x509dca8
        public WeaponTimeStackController(GameManager manager, InventoryViewModel inventoryViewModel, InventoryCellContainer container, WeaponInventoryStack stack)
            : base(manager, inventoryViewModel, container, stack)
        {
            _timeStack = (WeaponTimeInventoryStack)(object)stack;
            _time = _timeStack.WeaponTimeDescription.Time;
        }

        // PORTED_RVA: 0x509ddec
        public override void Show()
        {
            base.Show();
            UpdateTime();
        }

        // PORTED_RVA: 0x509defc
        protected override void UpdateStack()
        {
            UpdateTime();
        }

        // PORTED_RVA: 0x509de04
        private void UpdateTime()
        {
            Container.DurabilityBar.fillAmount = Mathf.Clamp01((float)((_timeStack.Time - Manager.TsNow.Now) / _time));
        }
    }
}
