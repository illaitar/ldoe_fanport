// PORTED_CLASS: Assets.Core.Game.Features.EasterTurkey.EasterTurkeyDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.Features.AnimalFarm;
using UnityEngine;

namespace Assets.Core.Game.Features.EasterTurkey
{
    public sealed class EasterTurkeyDialog : AnimalFarmDialogBase
    {
        private EasterTurkeySpawner _spawner;
        private bool _isAutoSpawnInProgress;
        private EasterTurkeySpawnFailReason _lastAutoSpawnFailReason;

        // PORTED_RVA: 0x486c984
        public override string DialogId => "turkey_house_dialog";

        // PORTED_RVA: 0x486c9c4
        protected override bool AnimateOnWorkbenchChanged => true;

        // PORTED_RVA: 0x486c9cc
        protected override bool AnimateOnFeedOrReset => true;

        // PORTED_RVA: 0x486c9d4
        protected override InventoryButtonsHandler BuildButtonsHandler(InventoryButtonsHandlerLootInventoriesParams inventoriesParams)
        {
            return new EasterTurkeyButtonsHandler(
                Manager,
                SceneController,
                InventoryUiController,
                (EasterTurkeyWorkbench)AnimalFarmWorkbench,
                OnInputCellUpdatedFromButtons,
                inventoriesParams);
        }

        // PORTED_RVA: 0x486caf0
        protected override void OnAfterShow()
        {
            _spawner = new EasterTurkeySpawner(new EasterTurkeySpawnRuntime(Manager, Manager.EntityContext.Location));
            _lastAutoSpawnFailReason = EasterTurkeySpawnFailReason.None;
            _ = ValidateInputStateAsync(false);
        }

        // PORTED_RVA: 0x486cbc0
        protected override void OnDisposed()
        {
            _spawner = null;
            _isAutoSpawnInProgress = false;
            _lastAutoSpawnFailReason = EasterTurkeySpawnFailReason.None;
        }

        // PORTED_RVA: 0x486cbe8
        protected override void OnFeedSucceeded()
        {
            _lastAutoSpawnFailReason = EasterTurkeySpawnFailReason.None;
        }

        // PORTED_RVA: 0x486cbf0
        protected override void OnReadyConsumed()
        {
            _lastAutoSpawnFailReason = EasterTurkeySpawnFailReason.None;
        }

        // PORTED_RVA: 0x486cbf8
        protected override void TryAutoSpawnIfReady(bool showNotification)
        {
            EasterTurkeyWorkbench workbench = AnimalFarmWorkbench as EasterTurkeyWorkbench;
            if (_isAutoSpawnInProgress || _spawner == null || workbench == null || workbench.Working || !workbench.Ready)
            {
                return;
            }

            EasterTurkeySpawnFailReason failReason;
            if (!EasterTurkeySpawnPointRegistry.TryGetSpawnPoint(workbench, out Transform spawnPoint))
            {
                failReason = EasterTurkeySpawnFailReason.SpawnPointMissing;
            }
            else
            {
                _isAutoSpawnInProgress = true;
                EasterTurkeySpawnResult result = _spawner.TrySpawn(workbench, spawnPoint);
                _isAutoSpawnInProgress = false;

                if (result.IsSuccess)
                {
                    _lastAutoSpawnFailReason = EasterTurkeySpawnFailReason.None;
                    ConsumeInputCellAmount(workbench.RequiredSeeds);
                    _ = ValidateInputStateAsync(false);
                    UpdateView(false);
                    ShowNotification(Description.SpawnSuccessTerm);
                    return;
                }

                failReason = result.FailReason;
            }

            HandleAutoSpawnFail(failReason, showNotification);
            UpdateView(false);
        }

        // PORTED_RVA: 0x486cd9c
        private void HandleAutoSpawnFail(EasterTurkeySpawnFailReason failReason, bool showNotification)
        {
            _lastAutoSpawnFailReason = failReason;
            if (!showNotification)
            {
                return;
            }

            if (failReason == EasterTurkeySpawnFailReason.RuntimeRejected)
            {
                ShowNotification(Description.SpawnFailedTerm);
            }
            else if (failReason == EasterTurkeySpawnFailReason.SpawnPointMissing)
            {
                ShowNotification(Description.SpawnPointMissingTerm);
            }
        }

        // PORTED_RVA: 0x486cfb4
        public EasterTurkeyDialog()
        {
        }
    }
}
