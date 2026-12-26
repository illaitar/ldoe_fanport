// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.TableModeItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.WeaponTable.Containers;
using Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.WeaponModules;
using Assets.Core.Models.WeaponModules.View;
using Extensions;
using UnityEngine;
using UnityEngine.EventSystems;
using Utils;

namespace Assets.Core.Game.Dialogs.WeaponTable
{
    public class TableModeItemController : ControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerClickHandler
    {
        [SerializeField]
        private TableModeItemContainer _container;

        private bool _mounted;
        private GameManager _manager;
        private Selection<TableModeItemController> _selection;
        private BuildingCollection _collectionModel;
        private WeaponModuleDescription _modeDescription;

        public string ModeId { get; private set; }

        // PORTED_RVA: 0x4db1bc8
        public void Init(GameManager manager, Selection<TableModeItemController> selection, string moduleId, bool mounted, bool saved, bool hasDuplicatedModuleInSharedSlots, bool hasIncompatibleModuleInSharedSlots)
        {
            ModeId = moduleId;
            _manager = manager;
            _selection = selection;
            _mounted = mounted;

            WeaponModuleView view = _manager.References.WeaponModuleView[ModeId];
            _container.SetIcon(_manager.LoadManager.GetSprite(view.Icon));
            _modeDescription = _manager.References.WeaponModules[ModeId];
            if (!string.IsNullOrEmpty(view.PlayerCollectionId))
            {
                _collectionModel = _manager.Player.Collections.Get<BuildingCollection>(view.PlayerCollectionId);
            }

            _container.Perk.SetActive(view.HasPerk);
            _container.Root.SetSafeActive(true);
            var elementalDescription = WeaponStackSlotsHelper.GetElementalAttackViewDescriptionFromModule(_manager.References, ModeId);
            elementalDescription.Draw(_container, _manager.LoadManager.GetSprite);
            CheckIsNewModule(moduleId);

            ModeCheckResult availableStatus = hasDuplicatedModuleInSharedSlots || hasIncompatibleModuleInSharedSlots
                ? ModeCheckResult.Locked
                : GetAvailableStatus();
            _container.SetAvailable(availableStatus);
            SetViewState(saved ? 2 : 0);
            _container.ChangeUiId("customize_weapon_mode_item_" + ModeId);
            Attach();
        }

        // PORTED_RVA: 0x4db1f30
        private bool CheckIsNewModule(string modelId)
        {
            bool isNew = !modelId.Contains("_default") &&
                         GetAvailableStatus() == ModeCheckResult.Available &&
                         !LdoePlayerPrefs.HasKey(string.Format("module_{0}", modelId));
            _container.ShowNewPanel(isNew);
            return isNew;
        }

        // PORTED_RVA: 0x4db2020
        public ModeCheckResult GetAvailableStatus()
        {
            if (_mounted)
            {
                return ModeCheckResult.Available;
            }

            if (_modeDescription.Requirement.Check(_manager.Player))
            {
                return ModeCheckResult.Available;
            }

            return _collectionModel.Description.Requirement.Check(_manager.Player)
                ? ModeCheckResult.Uncompleted
                : ModeCheckResult.Locked;
        }

        // PORTED_RVA: 0x4db2210
        private void SetViewState(int value)
        {
            _container.MountStateGroup.State = value;
        }

        // PORTED_RVA: 0x4db2238
        private void Attach()
        {
            _selection.Selected += OnSelected;
        }

        // PORTED_RVA: 0x4db22dc
        public void OnPointerDown(PointerEventData eventData)
        {
            if (_container.StateGroup.State == 2)
            {
                return;
            }

            Vector3 pos = _container.RootTransform.position;
            pos.y = Mathf.Min(pos.y, _container.MaxPosY);
            WeaponModuleView view = _manager.References.WeaponModuleView[ModeId];
            _manager.ModelView.TooltipModelView.HideTooltip();
            if (string.IsNullOrEmpty(view.Caption))
            {
                return;
            }

            float offsetY = string.IsNullOrEmpty(view.Description)
                ? _container.OffsetByY
                : -_container.RootTransform.rect.height;
            _manager.ModelView.TooltipModelView.ShowTooltip(
                view.Caption,
                view.Description,
                pos,
                new Vector3(_container.OffsetByX, offsetY, 0f));
            _manager.ModelView.TooltipModelView.CloseAfter(_container.DurationToShow);
        }

        // PORTED_RVA: 0x4db24d8
        public void OnPointerUp(PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x4db2504
        public void OnPointerClick(PointerEventData eventData)
        {
            _selection.Item = this;
        }

        // PORTED_RVA: 0x4db2558
        public override void Dispose()
        {
            Detach();
            _manager.ModelView.TooltipModelView.HideTooltip();
            if (_container.Root.activeSelf)
            {
                _container.Root.SetActive(false);
            }
        }

        // PORTED_RVA: 0x4db25a4
        private void Detach()
        {
            if (_selection != null)
            {
                _selection.Selected -= OnSelected;
            }
        }

        // PORTED_RVA: 0x4db2654
        private void RememberModule(string modelId)
        {
            LdoePlayerPrefs.SetInt(string.Format("module_{0}", modelId), 1);
            LdoePlayerPrefs.Save();
            _container.ShowNewPanel(false);
        }

        // PORTED_RVA: 0x4db2708
        private void OnSelected(Selection<TableModeItemController> self, TableModeItemController oldItem, TableModeItemController newItem)
        {
            if (oldItem != null)
            {
                oldItem._container.SelectionStateGroup.State = 0;
                _manager.Player.RemoveStateTrigger(oldItem._container.UiId);
            }

            if (newItem != null)
            {
                newItem._container.SelectionStateGroup.State = 1;
                _manager.Player.AddStateTrigger(newItem._container.UiId);
                if (newItem.CheckIsNewModule(newItem.ModeId))
                {
                    newItem.RememberModule(newItem.ModeId);
                }
            }
        }

        // PORTED_RVA: 0x4db288c
        public TableModeItemController()
        {
        }
    }
}
