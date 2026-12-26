// PORTED_CLASS: Assets.Core.Game.Features.EasterTurkey.EasterTurkeyStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Features.AnimalFarm;
using UnityEngine;

namespace Assets.Core.Game.Features.EasterTurkey
{
    public sealed class EasterTurkeyStructureController : AnimalFarmStructureControllerBase<EasterTurkeyWorkbench, EasterTurkeyStructureContainer>
    {
        private static readonly int DoorOpen = Animator.StringToHash("DoorOpen");
        private EasterTurkeySpawner _spawner;
        private EasterTurkeyPenAvatarController _penAvatarController;

        // PORTED_RVA: 0x486bdd8
        protected override bool ShouldResetWhenSpawnLimitReached => true;

        // PORTED_RVA: 0x486bde0
        protected override void OnAfterAttach()
        {
            _spawner = new EasterTurkeySpawner(new EasterTurkeySpawnRuntime(Manager, Manager.EntityContext.Location));
            _spawner.OnSpawn += OnSpawnTurkey;
            if (FarmWorkbench != null)
            {
                EasterTurkeySpawnPointRegistry.Register(FarmWorkbench, FarmContainer);
            }

            InitPenTurkeyAvatar();
        }

        // PORTED_RVA: 0x486c0ec
        protected override void OnAfterSetPosition(Vector3 position)
        {
            if (FarmWorkbench != null)
            {
                EasterTurkeySpawnPointRegistry.Register(FarmWorkbench, FarmContainer);
            }
        }

        // PORTED_RVA: 0x486c174
        protected override bool IsSpawnLimitReached()
        {
            if (FarmWorkbench == null || _spawner == null)
            {
                return false;
            }

            return _spawner.IsLimitReached(FarmWorkbench.Description);
        }

        // PORTED_RVA: 0x486c1e8
        protected override bool TrySpawnReady(Transform spawnTransform)
        {
            if (_spawner == null || FarmWorkbench == null)
            {
                return false;
            }

            return _spawner.TrySpawn(FarmWorkbench, spawnTransform).IsSuccess;
        }

        // PORTED_RVA: 0x486c24c
        protected override void OnStateApplied(FarmViewState state, bool forceStateUpdate)
        {
            bool hasWorkbench = FarmWorkbench != null;
            SetPenTurkeyVisible(hasWorkbench);
            if (hasWorkbench && (forceStateUpdate || _penAvatarController != null))
            {
                ApplyPenTurkeyState(state);
            }

            SetOptionalVisuals(state);
        }

        // PORTED_RVA: 0x486c620
        private void OnSpawnTurkey()
        {
            if (FarmContainer != null && FarmContainer.FurnitureAnimator != null)
            {
                FarmContainer.FurnitureAnimator.SetTrigger(DoorOpen);
            }

            if (_penAvatarController != null)
            {
                float delaySeconds = FarmContainer != null ? FarmContainer.PenTurkeyAwayWaitDuration : 0f;
                _penAvatarController.MoveAwayAndReturn(delaySeconds);
            }
        }

        // PORTED_RVA: 0x486bf58
        private void InitPenTurkeyAvatar()
        {
            if (FarmContainer == null || FarmContainer.PenTurkeyRoot == null)
            {
                return;
            }

            FarmContainer.PenTurkeyRoot.gameObject.SetActive(false);
            _penAvatarController = FarmContainer.PenTurkeyRoot.GetComponent<EasterTurkeyPenAvatarController>();
            if (_penAvatarController == null)
            {
                _penAvatarController = FarmContainer.PenTurkeyRoot.gameObject.AddComponent<EasterTurkeyPenAvatarController>();
            }

            _penAvatarController.Init(FarmContainer);
        }

        // PORTED_RVA: 0x486c300
        private void SetPenTurkeyVisible(bool value)
        {
            if (FarmContainer == null || FarmContainer.PenTurkeyRoot == null)
            {
                return;
            }

            GameObject go = FarmContainer.PenTurkeyRoot.gameObject;
            if (go.activeSelf != value)
            {
                go.SetActive(value);
            }
        }

        // PORTED_RVA: 0x486c3f0
        private void ApplyPenTurkeyState(FarmViewState state)
        {
            SetPenTurkeyVisible(true);
            if (FarmWorkbench == null || _penAvatarController == null || _penAvatarController.HasStartedWalking)
            {
                return;
            }

            if (state == FarmViewState.Working)
            {
                _penAvatarController.SetWorking();
            }
            else
            {
                _penAvatarController.SetInitialIdle();
            }
        }

        // PORTED_RVA: 0x486c4b0
        private void SetOptionalVisuals(FarmViewState state)
        {
            if (FarmContainer != null && FarmContainer.WaitingVisual != null)
            {
                FarmContainer.WaitingVisual.SetActive(state == FarmViewState.Waiting);
            }

            if (FarmContainer != null && FarmContainer.WorkingVisual != null)
            {
                FarmContainer.WorkingVisual.SetActive(state == FarmViewState.Working);
            }

            if (FarmContainer != null && FarmContainer.ReadyVisual != null)
            {
                FarmContainer.ReadyVisual.SetActive(state == FarmViewState.Ready);
            }
        }

        // PORTED_RVA: 0x486c750
        protected override void OnBeforeDispose()
        {
            if (FarmWorkbench != null)
            {
                EasterTurkeySpawnPointRegistry.Unregister(FarmWorkbench);
            }

            if (_spawner != null)
            {
                _spawner.OnSpawn -= OnSpawnTurkey;
            }

            _penAvatarController = null;
            _spawner = null;
        }

        // PORTED_RVA: 0x486c830
        public EasterTurkeyStructureController()
        {
        }
    }
}
