// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.WeaponTableDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.WeaponTable.Containers;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.WeaponTable
{
    public class WeaponTableDialogController : DialogController, ICancelHandler, IEventSystemHandler
    {
        [SerializeField]
        private WeaponTableDialogContainer _container;

        [SerializeField]
        private string _dialogId = "weapon_table";

        private readonly Selection<WeaponTableMenuCardController> _selection = new Selection<WeaponTableMenuCardController>();
        private HashSet<string> _stackTags;
        private HashSet<string> _filters;

        // PORTED_RVA: 0x4db7d90
        public override string DialogId => _dialogId;

        // PORTED_RVA: 0x4db7d98
        protected override void OnInit()
        {
            Attach();
        }

        // PORTED_RVA: 0x4db7d9c
        private void Attach()
        {
            _container.CloseButton.onClick.AddListener(OnCloseClick);
            _container.BackButton.onClick.AddListener(OnBackClick);
        }

        // PORTED_RVA: 0x4db7e94
        private void Detach()
        {
            _container.CloseButton.onClick.RemoveListener(OnCloseClick);
            _container.BackButton.onClick.RemoveListener(OnBackClick);
        }

        // PORTED_RVA: 0x4db7f8c
        private void OnBackClick()
        {
            _container.StateGroup.State = 0;
            _container.WeaponCustomizationController.Dispose();
            _container.WeaponModsDialogController.Dispose();
            _container.BackButton.gameObject.SetActive(false);
            Player player = Manager.Player;
            player.AddStateTrigger(_container.WeaponMenu.UiId);
            player.AddStateTrigger(_container.ModuleMenu.UiId);
        }

        // PORTED_RVA: 0x4db80c0
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x4db80d8
        protected override void OnShow()
        {
            _stackTags = DialogDescription.Params.GetHashSet<string>("stack_tags");
            _filters = DialogDescription.Params.GetHashSet<string>("filter");
            _container.Root.SetSafeActive(true);
            _container.StateGroup.State = 0;
            _container.ModuleMenu.Init(Manager, _selection, true);
            _container.WeaponMenu.Init(Manager, _selection, CheckWeaponAvailable());
            _selection.Selected += OnSelected;
            _container.BackButton.gameObject.SetActive(false);
            Player player = Manager.Player;
            player.AddStateTrigger(_container.WeaponMenu.UiId);
            player.AddStateTrigger(_container.ModuleMenu.UiId);
        }

        // PORTED_RVA: 0x4db87fc
        private void OnSelected(Selection<WeaponTableMenuCardController> self, WeaponTableMenuCardController oldItem, WeaponTableMenuCardController newItem)
        {
            _container.BackButton.gameObject.SetActive(true);
            HashSet<string> filterSet = new HashSet<string>(_filters.Select(x => x.ToLower()));
            if (newItem == _container.WeaponMenu)
            {
                _container.WeaponCustomizationController.Dispose();
                _container.WeaponCustomizationController.Init(Player, Manager, filterSet, _stackTags, _dialogId);
                _container.StateGroup.State = 1;
            }
            else
            {
                _container.WeaponModsDialogController.Dispose();
                _container.WeaponModsDialogController.Init(Manager, filterSet, _dialogId);
                _container.StateGroup.State = 2;
            }

            Player player = Manager.Player;
            player.RemoveStateTrigger(_container.WeaponMenu.UiId);
            player.RemoveStateTrigger(_container.ModuleMenu.UiId);
        }

        // PORTED_RVA: 0x4db83a4
        private bool CheckWeaponAvailable()
        {
            IEnumerable<IDurabilityInventoryStack> allStacks = new List<IDurabilityInventoryStack>();
            foreach (string tag in _stackTags)
            {
                IEnumerable<IDurabilityInventoryStack> inv = Manager.Player.Character.Inventories.GetStacksByTag<IDurabilityInventoryStack>(tag);
                IEnumerable<IDurabilityInventoryStack> equip = Manager.Player.Character.Equip.GetStacksByTag<IDurabilityInventoryStack>(tag);
                allStacks = allStacks.Concat(inv.Concat(equip).ToList());
            }

            return allStacks
                .Where(weaponStack => _filters.Count == 0 || _filters.Contains(weaponStack.Id))
                .Any(stack => Manager.References.WeaponModuleView.Weapons.Contains(stack.Id));
        }

        // PORTED_RVA: 0x4db8c14
        protected override void OnHide()
        {
            _container.Root.SetSafeActive(false);
            InnerDispose();
        }

        // PORTED_RVA: 0x4db8d44
        private void OnCloseClick()
        {
            Manager.ModelView.DialogsModel.Dialogs.HideDialog();
        }

        // PORTED_RVA: 0x4db8d78
        protected override void OnNativeReturn()
        {
            Manager.ModelView.DialogsModel.Dialogs.HideDialog();
        }

        // PORTED_RVA: 0x4db8d7c
        public void OnCancel(BaseEventData eventData)
        {
            Manager.ModelView.DialogsModel.Dialogs.HideDialog();
        }

        // PORTED_RVA: 0x4db8c44
        private void InnerDispose()
        {
            _container.WeaponCustomizationController.Dispose();
            _container.WeaponModsDialogController.Dispose();
            _container.ModuleMenu.Dispose();
            _container.WeaponMenu.Dispose();
            Player player = Manager.Player;
            player.RemoveStateTrigger(_container.WeaponMenu.UiId);
            player.RemoveStateTrigger(_container.ModuleMenu.UiId);
        }

        // PORTED_RVA: 0x4db8d80
        protected override void OnDispose()
        {
            Detach();
            InnerDispose();
        }

        // PORTED_RVA: 0x4db8d98
        public WeaponTableDialogController()
        {
        }
    }
}
