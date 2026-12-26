// PORTED_CLASS: Assets.Core.Game.Features.AnimalFarm.AnimalFarmStructureControllerBase`2
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle.Builder;
using Assets.Core.Manager.Audio;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using UnityEngine;

namespace Assets.Core.Game.Features.AnimalFarm
{
    public abstract class AnimalFarmStructureControllerBase<TWorkbench, TContainer> : WorkbenchStructureController
        where TWorkbench : AnimalFarmWorkbench
        where TContainer : AnimalFarmStructureContainerBase
    {
        protected enum FarmViewState
        {
            Waiting = 0,
            Working = 1,
            Ready = 2
        }

        private TContainer _container;
        private TWorkbench _workbench;
        private bool _isAutoSpawnInProgress;
        private bool _isAutoRestartInProgress;
        private bool _isResetGrowthInProgress;
        private double _lastTickTs;
        private ISoundUnit _workingSound;
        private float _workingSoundTimer;
        private FarmViewState _appliedState;

        // PORTED_RVA: 0x86b75e0
        protected TContainer FarmContainer => _container;

        // PORTED_RVA: 0x86b75e8
        protected TWorkbench FarmWorkbench => _workbench;

        // PORTED_RVA: 0x86b75f0
        protected FarmViewState AppliedState => _appliedState;

        // PORTED_RVA: 0x86b75f8
        protected virtual bool ShouldResetWhenSpawnLimitReached => false;

        // PORTED_RVA: 0x86b7600
        protected override void OnInit()
        {
            base.OnInit();
            _container = (TContainer)Container;
        }

        // PORTED_RVA: 0x86b76d4
        protected override void OnAttach()
        {
            base.OnAttach();
            _workbench = WorkbenchFurniture.Workbench as TWorkbench;
            if (_workbench != null)
            {
                _workbench.Changed += OnWorkbenchChanged;
            }

            Manager.ModelView.SecondsRate.OnTick -= OnSecondsTick;
            Manager.ModelView.SecondsRate.OnTick += OnSecondsTick;
            OnAfterAttach();
            RefreshState(true);
        }

        // PORTED_RVA: 0x86b78cc
        protected override void OnSetPosition(Vector3 position)
        {
            base.OnSetPosition(position);
            OnAfterSetPosition(position);
            RefreshState(true);
        }

        // PORTED_RVA: 0x86b7948
        protected override void Update()
        {
            base.Update();
            UpdateWorkingSound(Time.deltaTime);
        }

        // PORTED_RVA: 0x86b798c
        protected virtual void OnAfterAttach()
        {
        }

        // PORTED_RVA: 0x86b7990
        protected virtual void OnAfterSetPosition(Vector3 position)
        {
        }

        // PORTED_RVA: 0x86b7994
        protected void RefreshState(bool forceStateUpdate = false)
        {
            TryResetGrowthIfInputInsufficient();
            TryAutoSpawnIfReady();
            FarmViewState currentState = GetCurrentState();
            ApplyState(currentState);
            OnStateApplied(currentState, forceStateUpdate);
        }

        // PORTED_RVA: 0x86b7a54
        private void OnWorkbenchChanged(IWorkbench workbench)
        {
            RefreshState(false);
        }

        // PORTED_RVA: 0x86b7a68
        private void OnSecondsTick()
        {
            double now = Manager.TsNow.Now;
            if (_lastTickTs == now)
            {
                return;
            }

            _lastTickTs = now;
            if (_workbench == null)
            {
                return;
            }

            if (_workbench.Working)
            {
                if (_workbench.GetClampProgress() >= 1d)
                {
                    RefreshState(false);
                }
            }
            else if (_workbench.Ready)
            {
                TryAutoSpawnIfReady();
            }
            else if (!IsSpawnLimitReached())
            {
                TryRestartFromStoredInputIfPossible();
            }
        }

        // PORTED_RVA: 0x86b7bec
        protected virtual bool IsSpawnLimitReached()
        {
            return _workbench != null && _workbench.IsSpawnLimitReached();
        }

        // PORTED_RVA: 0x86b7c00
        protected virtual bool CanAutoSpawnAt(Transform spawnTransform)
        {
            return spawnTransform != null;
        }

        protected abstract bool TrySpawnReady(Transform spawnTransform);

        // PORTED_RVA: 0x86b7c5c
        protected virtual void OnSpawnSucceeded()
        {
            Manager.AnalyticsManager.CustomTrack(true, true, "builder", "use_furniture", _workbench.Description.AnalyticsLabel, 1, string.Empty, null);
        }

        // PORTED_RVA: 0x86b7d20
        private void TryAutoSpawnIfReady()
        {
            if (_isAutoSpawnInProgress || _workbench == null || !IsPositionSet)
            {
                return;
            }

            if (!_workbench.CanSpawn() || IsSpawnLimitReached())
            {
                return;
            }

            Transform spawnTransform = _container != null ? _container.GetSpawnTransformOrDefault() : null;
            if (!CanAutoSpawnAt(spawnTransform))
            {
                return;
            }

            _isAutoSpawnInProgress = true;
            bool spawned = TrySpawnReady(spawnTransform);
            _isAutoSpawnInProgress = false;

            if (spawned)
            {
                ConsumeInputCellAmount(GetInputCell(), _workbench.RequiredSeeds);
                OnSpawnSucceeded();
                TryRestartFromStoredInputIfPossible();
            }
        }

        // PORTED_RVA: 0x86b7e84
        private async void TryRestartFromStoredInputIfPossible()
        {
            if (_isAutoRestartInProgress || _workbench == null || !_workbench.CanFeed() || IsSpawnLimitReached())
            {
                return;
            }

            IInventoryCell inputCell = GetInputCell();
            if (inputCell == null || inputCell.IsEmpty())
            {
                return;
            }

            IInventoryStack stack = inputCell.Stack;
            if (stack == null || !_workbench.IsCorrectFeedStack(stack.Id) || stack.GetAmount() < _workbench.RequiredSeeds)
            {
                return;
            }

            _isAutoRestartInProgress = true;
            await _workbench.Feed(stack.Id, stack.GetAmount());
            _isAutoRestartInProgress = false;
        }

        // PORTED_RVA: 0x86b7f10
        private bool HasEnoughReservedResourceInInput()
        {
            if (_workbench == null)
            {
                return false;
            }

            IInventoryCell inputCell = GetInputCell();
            if (inputCell == null || inputCell.IsEmpty())
            {
                return false;
            }

            IInventoryStack stack = inputCell.Stack;
            if (stack == null)
            {
                return false;
            }

            return _workbench.HasEnoughReservedResource(stack.Id, stack.GetAmount());
        }

        // PORTED_RVA: 0x86b8138
        private async void TryResetGrowthIfInputInsufficient()
        {
            if (_isResetGrowthInProgress || _workbench == null || (!_workbench.Working && !_workbench.Ready))
            {
                return;
            }

            if ((IsSpawnLimitReached() && ShouldResetWhenSpawnLimitReached) || !HasEnoughReservedResourceInInput())
            {
                _isResetGrowthInProgress = true;
                await _workbench.ResetGrowth();
                _isResetGrowthInProgress = false;
            }
        }

        // PORTED_RVA: 0x86b81c4
        protected IInventoryCell GetInputCell()
        {
            if (_workbench?.InputInventories?.InventoryParts == null || _workbench.InputInventories.InventoryParts.Count == 0)
            {
                return null;
            }

            IInventory inventory = _workbench.InputInventories.InventoryParts[0];
            if (inventory.Cells == null || inventory.Cells.Count == 0)
            {
                return null;
            }

            return inventory.Cells[0];
        }

        // PORTED_RVA: 0x86b84a4
        protected static void ConsumeInputCellAmount(IInventoryCell cell, int consumeAmount)
        {
            if (cell == null || consumeAmount <= 0 || cell.IsEmpty())
            {
                return;
            }

            IInventoryStack stack = cell.Stack;
            if (stack == null)
            {
                return;
            }

            if (stack.GetAmount() - consumeAmount < 1)
            {
                cell.Clear();
            }
            else
            {
                stack.ChangeAmount(-consumeAmount);
            }
        }

        // PORTED_RVA: 0x86b86c8
        protected FarmViewState GetCurrentState()
        {
            if (_workbench == null)
            {
                return FarmViewState.Waiting;
            }

            if (_workbench.Ready)
            {
                return FarmViewState.Ready;
            }

            return _workbench.Working ? FarmViewState.Working : FarmViewState.Waiting;
        }

        // PORTED_RVA: 0x86b8724
        protected virtual void OnStateApplied(FarmViewState state, bool forceStateUpdate)
        {
        }

        // PORTED_RVA: 0x86b8728
        private void ApplyState(FarmViewState state)
        {
            if (_appliedState != state)
            {
                OnStateChanged(_appliedState, state);
            }

            _appliedState = state;
            var viewState = _container != null ? _container.ViewState : null;
            if (viewState != null)
            {
                viewState.State = (int)state;
            }
        }

        // PORTED_RVA: 0x86b8808
        private void OnStateChanged(FarmViewState oldState, FarmViewState newState)
        {
            if (newState == FarmViewState.Working)
            {
                float period = _container != null ? _container.WorkingSfxPeriod : 1f;
                _workingSoundTimer = Mathf.Max(0.01f, period);
            }
            else
            {
                StopWorkingSound();
                _workingSoundTimer = 0f;
            }
        }

        // PORTED_RVA: 0x86b88b4
        private void UpdateWorkingSound(float deltaTime)
        {
            if (_container == null || _workbench == null || _appliedState != FarmViewState.Working || !_workbench.Working)
            {
                StopWorkingSound();
                return;
            }

            if (_container.WorkingSfxIds == null || _container.WorkingSfxIds.Length == 0)
            {
                return;
            }

            _workingSoundTimer -= deltaTime;
            if (_workingSoundTimer <= 0f)
            {
                PlayRandomWorkingSound();
                _workingSoundTimer = Mathf.Max(0.01f, _container.WorkingSfxPeriod);
            }
        }

        // PORTED_RVA: 0x86b89d8
        private void PlayRandomWorkingSound()
        {
            if (_container == null || _container.WorkingSfxIds == null || _container.WorkingSfxIds.Length == 0)
            {
                return;
            }

            string soundId = GetRandomWorkingSoundId();
            if (!string.IsNullOrEmpty(soundId))
            {
                _workingSound?.Stop();
                _workingSound = Manager.SoundManager.PlaySound(soundId, _container.transform, false, 0f);
            }
        }

        // PORTED_RVA: 0x86b8b40
        private string GetRandomWorkingSoundId()
        {
            if (_container == null || _container.WorkingSfxIds == null || _container.WorkingSfxIds.Length == 0)
            {
                return string.Empty;
            }

            return _container.WorkingSfxIds[Random.Range(0, _container.WorkingSfxIds.Length)];
        }

        // PORTED_RVA: 0x86b8c10
        private void StopWorkingSound()
        {
            if (_workingSound != null)
            {
                _workingSound.Stop();
                _workingSound = null;
            }
        }

        // PORTED_RVA: 0x86b8cc8
        protected virtual void OnBeforeDispose()
        {
        }

        // PORTED_RVA: 0x86b8ccc
        public override void BlueprintViewChanded(bool selectable)
        {
            RefreshState(false);
        }

        // PORTED_RVA: 0x86b8ce0
        public override void Dispose()
        {
            base.Dispose();
            Manager.ModelView.SecondsRate.OnTick -= OnSecondsTick;
            if (_workbench != null)
            {
                _workbench.Changed -= OnWorkbenchChanged;
            }

            StopWorkingSound();
            OnBeforeDispose();
        }

        // PORTED_RVA: 0x86b8e08
        protected AnimalFarmStructureControllerBase()
        {
        }
    }
}
