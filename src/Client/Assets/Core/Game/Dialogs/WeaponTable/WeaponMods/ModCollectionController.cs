// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.ModCollectionController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.Containers;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.WeaponModules;
using Assets.Core.Models.WeaponModules.View;

namespace Assets.Core.Game.Dialogs.WeaponTable.WeaponMods
{
    public class ModCollectionController : ControllerBase
    {
        public ModCollectionContainer Container;
        private GameManager _manager;
        private string _modeId;
        private string _dialogId;
        private BuildingCollection _collectionModel;
        private WeaponModuleDescription _modeDescription;
        private WeaponModuleView _weaponModuleView;

        // PORTED_RVA: 0x4dc0818
        public void Init(GameManager manager, string modeId, string dialogId)
        {
            _manager = manager;
            _modeId = modeId;
            _dialogId = dialogId;
            _modeDescription = _manager.References.WeaponModules[_modeId];
            _weaponModuleView = manager.References.WeaponModuleView[modeId];
            BuildingCollection collection = manager.Player.Collections.Get<BuildingCollection>(_weaponModuleView.PlayerCollectionId);
            AttachCollection(collection);
            UpdateMode();
        }

        // PORTED_RVA: 0x4dc0a74
        private void UpdateMode()
        {
            Container.SingleMode.Dispose();
            Container.ModCollectionInfo.Dispose();
            Container.ModCollectionItems.Dispose();
            ModeCheckResult checkResult = CheckAvailable();
            if (checkResult != ModeCheckResult.Available && checkResult != ModeCheckResult.Locked)
            {
                Container.CollectionModeActive(true);
                Container.ModCollectionInfo.Init(_manager, _modeId);
                Container.ModCollectionItems.Init(_manager, _modeId);
                return;
            }

            Container.CollectionModeActive(false);
            Container.SingleMode.Init(_manager, _modeId, _dialogId, !_weaponModuleView.AvoidToShop);
        }

        // PORTED_RVA: 0x4dc1b64
        private void CollectionModelOnChanged(IBuildingCollection collection)
        {
            UpdateMode();
        }

        // PORTED_RVA: 0x4dc0b70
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

        // PORTED_RVA: 0x4dc1b68
        private void OnCollectionCompleted(IBuildingCollection collection)
        {
            UpdateMode();
            _manager.AnalyticsManager.EnqueueDevToDevEvent("recipes", "finish", collection.Description.Id, 1, "", null);
        }

        // PORTED_RVA: 0x4dc1ca8
        public override void Dispose()
        {
            Container.SingleMode.Dispose();
            Container.ModCollectionInfo.Dispose();
            Container.ModCollectionItems.Dispose();
            DetachCollection();
        }

        // PORTED_RVA: 0x4dc1d10
        private void DetachCollection()
        {
            if (_collectionModel == null)
            {
                return;
            }

            _collectionModel.Completed -= OnCollectionCompleted;
            _collectionModel.Changed -= CollectionModelOnChanged;
            _collectionModel = null;
        }

        // PORTED_RVA: 0x4dc097c
        private void AttachCollection(BuildingCollection buildingCollection)
        {
            _collectionModel = buildingCollection;
            _collectionModel.Completed += OnCollectionCompleted;
            _collectionModel.Changed += CollectionModelOnChanged;
        }

        // PORTED_RVA: 0x4dc1df8
        public ModCollectionController()
        {
        }
    }
}
