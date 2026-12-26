// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.MenuPanelElementController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle.Gui.Tooltip;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.WeaponTable.Containers;
using Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.WeaponModules.View;
using Assets.Core.Models.WeaponSlots;
using Extensions;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.WeaponTable
{
    public class MenuPanelElementController : ControllerBase, IPointerClickHandler, IEventSystemHandler
    {
        [SerializeField]
        private MenuPanelElementContainer _container;

        private static readonly Color32 EmptyCellColor = new Color32(0, 0, 0, 0xaa);
        private GameManager _manager;
        private Selection<MenuPanelElementController> _selection;
        private WeaponModulesTooltipRarityViewDescription _weaponModulesTooltipRarityViewDescription;

        public WeaponInventoryStack Stack { get; private set; }
        public bool Inited { get; private set; }
        public bool IsInteractable { get; private set; }

        // PORTED_RVA: 0x4daf59c
        public MenuPanelElementContainer Container => _container;

        // PORTED_RVA: 0x4daf5a4
        public void Init(GameManager manager, Selection<MenuPanelElementController> selection, WeaponInventoryStack stack, bool interactable)
        {
            Inited = false;
            Stack = stack;
            _manager = manager;
            _selection = selection;
            IsInteractable = interactable;
            _container.Icon.sprite = _manager.LoadManager.GetSprite(Stack.Id);
            _container.Icon.SetNativeSize();
            _weaponModulesTooltipRarityViewDescription = _manager.References.WeaponModulesTooltipRarityViewDescription;
            SetElementalModifier();
            UpdateSlots();
            _container.StateGroup.State = 0;
            Attach();
            Inited = true;
        }

        // PORTED_RVA: 0x4daf744
        private void SetElementalModifier()
        {
            WeaponStackSlotsHelper.GetElementalAttackViewDescription(_manager.References, Stack)
                .Draw(_container, _manager.LoadManager.GetSprite);
        }

        // PORTED_RVA: 0x4daf868
        public void UpdateSlots()
        {
            string slotsText = string.Empty;
            int activeCount = 0;
            int hiddenCount = 0;
            foreach (KeyValuePair<string, WeaponSlot> pair in Stack.Slots)
            {
                WeaponSlot slot = pair.Value;
                if (slot.Description.Hidden)
                {
                    hiddenCount++;
                }
                else if (slot.Description.DefaultModule != slot.CurrentModule.Id)
                {
                    activeCount++;
                    string rarityId = _manager.References.WeaponModuleView[slot.CurrentModule.Id].Rarity;
                    WeaponModuleRarityViewDescription rarityView = _weaponModulesTooltipRarityViewDescription.ViewDescriptions[rarityId];
                    slotsText += $"<color=#{ColorUtility.ToHtmlStringRGBA(rarityView.PointColor)}>{'.'}";
                }
            }

            int emptyCount = Stack.Description.Slots.Count - (activeCount + hiddenCount);
            if (emptyCount > 0)
            {
                slotsText = string.Concat("<color=#", ColorUtility.ToHtmlStringRGBA(EmptyCellColor), ">", new string('.', emptyCount), slotsText);
            }

            _container.CountLabel.text = slotsText;
        }

        // PORTED_RVA: 0x4daff10
        private void Attach()
        {
            Stack.Changed += StackOnChanged;
        }

        // PORTED_RVA: 0x4daffb4
        private void Detach()
        {
            Stack.Changed -= StackOnChanged;
        }

        // PORTED_RVA: 0x4db0058
        public void Select()
        {
            if (IsInteractable)
            {
                _selection.Item = this;
            }
        }

        // PORTED_RVA: 0x4db00c0
        public void OnPointerClick(PointerEventData eventData)
        {
            if (!IsInteractable)
            {
                return;
            }

            _manager.SoundManager.PlaySound("sounds/interface/main_click");
            _selection.Item = this;
        }

        // PORTED_RVA: 0x4db0158
        public override void Dispose()
        {
            Detach();
            _container.Root.SetSafeActive(false);
            Inited = false;
        }

        // PORTED_RVA: 0x4db018c
        private void StackOnChanged(IInventoryStack stack)
        {
            UpdateSlots();
            SetElementalModifier();
        }

        // PORTED_RVA: 0x4db01a4
        public MenuPanelElementController()
        {
        }
    }
}
