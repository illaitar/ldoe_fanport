// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.WeaponItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.Containers;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders;
using Extensions;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.WeaponTable.WeaponMods
{
    public class WeaponItemController : ControllerBase, IPointerClickHandler, IEventSystemHandler
    {
        [Space]
        public WeaponItemContainer Container;
        private GameManager _manager;
        private Selection<WeaponItemController> _selection;

        // PORTED_RVA: 0x4dc5bac
        public string WeaponId { get; private set; }

        // PORTED_RVA: 0x4dc5bbc
        public void Init(GameManager manager, Selection<WeaponItemController> selection, string weaponId)
        {
            _manager = manager;
            _selection = selection;
            WeaponId = weaponId;
            InventoryStackView stackView = _manager.References.InventoryStackViews[WeaponId];
            Container.Icon.sprite = _manager.LoadManager.GetSprite(stackView.Sprite);
            Container.Icon.SetNativeSize();
            Container.Root.SetSafeActive(true);
            SetElementalModifier(weaponId);
            Container.ChangeUIId("weapon_mods_cell_" + WeaponId);
        }

        // PORTED_RVA: 0x4dc5e70
        public void OnPointerClick(PointerEventData eventData)
        {
            _selection.Item = this;
        }

        // PORTED_RVA: 0x4dc5ec4
        public override void Dispose()
        {
            Container.Root.SetSafeActive(false);
            _manager.Player.RemoveStateTrigger(Container.UiId);
        }

        // PORTED_RVA: 0x4dc5f34
        public void SetSelected(bool value)
        {
            Container.SelectionStateGroup.State = value ? 1 : 0;
            if (value)
            {
                _manager.Player.AddStateTrigger(Container.UiId);
                return;
            }

            _manager.Player.RemoveStateTrigger(Container.UiId);
        }

        // PORTED_RVA: 0x4dc5d30
        private void SetElementalModifier(string weaponId)
        {
            WeaponStackSlotsHelper.GetElementalAttackViewDescription(_manager.References, weaponId).Draw(Container, _manager.LoadManager.GetSprite);
        }

        // PORTED_RVA: 0x4dc5fd8
        public WeaponItemController()
        {
        }
    }
}
