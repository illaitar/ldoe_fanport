// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.PoliceStationDistributorController
using System.Collections;
using Assets.Core.Game.Dialogs.Inventory.PoliceStation;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public class PoliceStationDistributorController : global::Assets.Core.Game.Battle.Location.Generation.LocationChestController
    {
        protected global::Assets.Core.Game.Battle.Location.Generation.PoliceStationDistributorContainer ConveyorContainer;
        private global::Assets.Core.Models.Users.LocationModel _location;
        private bool _boxShown;
        private global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Dialogs.Inventory.PoliceStation.RewardChestViewDescription> _chests;
        private global::UnityEngine.Coroutine _showBox;

        // PORTED_RVA: 0x4ad7654
        public override void Init(global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer container, global::Assets.Core.Models.Users.LocationObject.ILocationObject locationObject, global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Manager.IViewContext viewContext)
        {
            ConveyorContainer = (PoliceStationDistributorContainer)Container;
            base.Init(container, locationObject, context, viewContext);
            _location = _context.LocationModel;
            _chests = new RewardChestDialogViewDescription(_context.References.Dialogs["reward_chest"].Params).Chests;
            if (ConveyorContainer.RepairedGO != null)
            {
                ConveyorContainer.RepairedGO.SetSafeActive(true);
            }
            LootModel.Inventories.InventoryChanged += OnInventoryChanged;
            InitRewardBox(true);
        }

        // PORTED_RVA: 0x4ad79ec
        protected void OnInventoryChanged(global::Assets.Core.Models.InventoryModels.IInventories inventories)
        {
            if (!_boxShown && GetBoxIndex() != -1)
            {
                _showBox = StartCoroutine(DelayedShowBox());
            }
        }

        // PORTED_RVA: 0x4ad7bb8
        // PORTED_RVA: 0x4ad8054
        private global::System.Collections.IEnumerator DelayedShowBox()
        {
            _boxShown = true;
            while (_context.ManagerModelView.DialogsModel.Dialogs.IsShown)
            {
                yield return new WaitForSeconds(0.1f);
            }
            ShowBox();
            _showBox = null;
        }

        // PORTED_RVA: 0x4ad791c
        private void InitRewardBox(bool instantly)
        {
            if (GetBoxIndex() == -1)
            {
                ConveyorContainer.LootBoxGO.SetSafeActive(false);
                ConveyorContainer.DisabledScreen.SetSafeActive(false);
                ConveyorContainer.LootObjectMoveAnimation.PlayInvert(instantly);
                _boxShown = false;
            }
            else
            {
                SetBoxMesh();
                ConveyorContainer.LootObjectMoveAnimation.Play(instantly);
                ConveyorContainer.DisabledScreen.SetSafeActive(true);
                _boxShown = true;
            }
        }

        // PORTED_RVA: 0x4ad7ce0
        protected void ShowBox()
        {
            SetBoxMesh();
            ConveyorContainer.DisabledScreen.SetSafeActive(true);
            ConveyorContainer.LootObjectMoveAnimation.Play();
            _viewContext.SoundManager.PlaySound("sounds_police_station_ticket_terminal", Container.transform);
        }

        // PORTED_RVA: 0x4ad7c4c
        protected void SetBoxMesh()
        {
            ConveyorContainer.LootBoxGO.SetSafeActive(true);
            int boxIndex = GetBoxIndex();
            ConveyorContainer.BoxMeshFilter.sharedMesh = ConveyorContainer.Meshes[boxIndex];
        }

        // PORTED_RVA: 0x4ad7a3c
        protected int GetBoxIndex()
        {
            return (int)_location.Resources[_chests[LootModel.Id].LocationResourceId].GetAmount() - 1;
        }

        // PORTED_RVA: 0x4ad7e80
        public override bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            return !LootModel.Inventories.IsEmpty();
        }

        // PORTED_RVA: 0x4ad7f38
        public override void Dispose()
        {
            if (_showBox != null)
            {
                StopCoroutine(_showBox);
            }
            LootModel.Inventories.InventoryChanged -= OnInventoryChanged;
            base.Dispose();
        }

        // PORTED_RVA: 0x4ad8048
        public PoliceStationDistributorController()
        {
        }
    }
}
