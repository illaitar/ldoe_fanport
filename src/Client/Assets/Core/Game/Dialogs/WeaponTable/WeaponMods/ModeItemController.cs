// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.ModeItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.Containers;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.WeaponModules;
using Assets.Core.Models.WeaponModules.View;
using Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders;
using Extensions;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.WeaponTable.WeaponMods
{
    public class ModeItemController : ControllerBase, IPointerClickHandler, IEventSystemHandler
    {
        [Space]
        public ModeItemContainer Container;
        private GameManager _manager;
        private Selection<ModeItemController> _selection;
        private BuildingCollection _collectionModel;
        private WeaponModuleDescription _modeDescription;
        private Coroutine _progressAnimation;

        // PORTED_RVA: 0x4dc2f84
        public string ModeId { get; private set; }

        // PORTED_RVA: 0x4dc2f94
        public void Init(GameManager manager, Selection<ModeItemController> selection, string modeId)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _selection = selection;
            ModeId = modeId;
            WeaponModuleView view = _manager.References.WeaponModuleView[ModeId];
            Container.SetIcon(_manager.LoadManager.GetSprite(view.Icon));
            Container.Icon.SetNativeSize();
            WeaponStackSlotsHelper.GetElementalAttackViewDescriptionFromModule(manager.References, modeId).Draw(Container, _manager.LoadManager.GetSprite);
            Container.SetPerk(view.HasPerk);
            _modeDescription = _manager.References.WeaponModules[ModeId];
            if (!string.IsNullOrEmpty(view.PlayerCollectionId))
            {
                _collectionModel = manager.Player.Collections.Get<BuildingCollection>(view.PlayerCollectionId);
                _collectionModel.Completed += OnCollectionCompleted;
                _collectionModel.Changed += OnCollectionChanged;
            }

            _selection.Selected += OnSelected;
            Container.Root.SetSafeActive(true);
            Container.ChangeUIId("weapon_mod_item_" + ModeId);
            UpdateState();
            Container.Progress.fillAmount = GetCollectionCompletePercent();
        }

        // PORTED_RVA: 0x4dc34e8
        private void OnCollectionChanged(IBuildingCollection collection)
        {
            if (_progressAnimation != null)
            {
                StopCoroutine(_progressAnimation);
                _progressAnimation = null;
            }

            _progressAnimation = StartCoroutine(AnimateProgress());
        }

        // PORTED_RVA: 0x4dc35cc
        private IEnumerator AnimateProgress()
        {
            float startFill = Container.Progress.fillAmount;
            float targetFill = GetCollectionCompletePercent();
            float deltaFill = targetFill - startFill;
            const float duration = 0.25f;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                Container.Progress.fillAmount = startFill + deltaFill * (elapsed / duration);
                yield return new WaitForEndOfFrame();
            }

            Container.Progress.fillAmount = targetFill;
            _progressAnimation = null;
        }

        // PORTED_RVA: 0x4dc3660
        private float GetCollectionCompletePercent()
        {
            if (_collectionModel == null)
            {
                return 1f;
            }

            if (CheckAvailable() == ModeCheckResult.Available)
            {
                return 1f;
            }

            float maxTotal = 0f;
            float currentTotal = 0f;
            foreach (KeyValuePair<string, IntPrivate> amount in _collectionModel.Amounts)
            {
                maxTotal += _collectionModel.Description.Collections[amount.Key].GetValue();
                currentTotal += amount.Value.GetValue();
            }

            return currentTotal / maxTotal;
        }

        // PORTED_RVA: 0x4dc3ccc
        private void OnSelected(Selection<ModeItemController> self, ModeItemController olditem, ModeItemController newitem)
        {
            bool isSelected = newitem == this;
            Container.SetSelect(isSelected);
            if (isSelected)
            {
                _manager.Player.AddStateTrigger(Container.UiId);
                return;
            }

            _manager.Player.RemoveStateTrigger(Container.UiId);
        }

        // PORTED_RVA: 0x4dc3e00
        private void OnCollectionCompleted(IBuildingCollection collection)
        {
            UpdateState();
            UpdateProgress();
        }

        // PORTED_RVA: 0x4dc34bc
        private void UpdateProgress()
        {
            Container.Progress.fillAmount = GetCollectionCompletePercent();
        }

        // PORTED_RVA: 0x4dc3ae4
        public ModeCheckResult CheckAvailable()
        {
            if (_modeDescription.Requirement.Check(_manager.Player))
            {
                return ModeCheckResult.Available;
            }

            return _collectionModel.Description.Requirement.Check(_manager.Player)
                ? ModeCheckResult.Uncompleted
                : ModeCheckResult.Locked;
        }

        // PORTED_RVA: 0x4dc3498
        public void UpdateState()
        {
            Container.SetAvailable(CheckAvailable());
        }

        // PORTED_RVA: 0x4dc3e9c
        public void OnPointerClick(PointerEventData eventData)
        {
            _selection.Item = this;
        }

        // PORTED_RVA: 0x4dc3ef0
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            _selection.Selected -= OnSelected;
            if (_collectionModel != null)
            {
                _collectionModel.Completed -= OnCollectionCompleted;
                _collectionModel.Changed -= OnCollectionChanged;
                _collectionModel = null;
            }

            Container.Root.SetSafeActive(false);
            _manager.Player.RemoveStateTrigger(Container.UiId);
            CallDisposed();
        }

        // PORTED_RVA: 0x4dc40b8
        public ModeItemController()
        {
        }
    }
}
