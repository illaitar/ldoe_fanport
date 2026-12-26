// PORTED_CLASS: Assets.Core.Game.Battle.Builder.MultiWorkbenchStructureController
using System;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;

namespace Assets.Core.Game.Battle.Builder
{
    public class MultiWorkbenchStructureController : BuilderStructureControllerBase, IUseTargetController, ITargetController, ILocationObjectTargetController
    {
        private bool _fxInitialized;
        private static readonly int EmitValue;
        private MaterialPropertyBlock _propertyBlock;
        private ITimer _updateTimer;
        private bool _updateInProcess;
        private WorkbenchStructureContainer _workbenchStructureContainer;

        // PORTED_RVA: 0x4c3ccdc
        public event Action<ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4c3ce3c
        public MultiWorkbenchFurnitureBuilding MultiWorkbenchFurniture { get; private set; }

        // PORTED_RVA: 0x4c3ce4c
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4c3ce5c
        public virtual ILocationObject LocationObject => MultiWorkbenchFurniture;

        // PORTED_RVA: 0x4c3ce64
        public virtual float Radius => Container.UseCollider.radius;

        // PORTED_RVA: 0x4c3ce88
        public virtual string ControllerTag => GetTag("workbench");

        // PORTED_RVA: 0x4c3ced4
        public virtual Transform Transform => Container.UseTransform;

        // PORTED_RVA: 0x4c3ceec
        public virtual Collider Collider => Container.Collider;

        // PORTED_RVA: 0x4c3cf04
        public bool FXStarted { get; protected set; }

        // PORTED_RVA: 0x4c3de2c
        static MultiWorkbenchStructureController()
        {
            EmitValue = Shader.PropertyToID("_EmitValue");
        }

        // PORTED_RVA: 0x4c3c004
        public MultiWorkbenchStructureController()
        {
            _updateTimer = EmptyTimer.Instance;
        }

        // PORTED_RVA: 0x4c3ae58
        protected override void OnInit()
        {
            _workbenchStructureContainer = (WorkbenchStructureContainer)Container;
            base.OnInit();
            _updateTimer = Manager.ModelView.Timers.BuildTimer(1.0, false);
            IsInitialized = true;
        }

        // PORTED_RVA: 0x4c3b43c
        protected override async void OnAttach()
        {
            MultiWorkbenchFurniture = (MultiWorkbenchFurnitureBuilding)Building;
            foreach (var workbench in MultiWorkbenchFurniture.Workbenches)
            {
                workbench.Started += WorkbenchOnStarted;
                workbench.Stopped += WorkbenchOnStopped;
            }

            foreach (var workbench in MultiWorkbenchFurniture.Workbenches)
            {
                await workbench.Update();
            }

            UpdateFx();
        }

        // PORTED_RVA: 0x4c3cf14
        protected override Vector3 OnUpdatePosition()
        {
            return Transform.position;
        }

        // PORTED_RVA: 0x4c3cf3c
        public async void OnEnable()
        {
            _propertyBlock = new MaterialPropertyBlock();
            if (MultiWorkbenchFurniture == null)
            {
                return;
            }

            foreach (var workbench in MultiWorkbenchFurniture.Workbenches)
            {
                await workbench.Update();
            }

            UpdateFx();
        }

        // PORTED_RVA: 0x4c3cfe0
        protected virtual async void Update()
        {
            if (!IsInitialized || MultiWorkbenchFurniture == null || !_updateTimer.IsCompleted || _updateInProcess)
            {
                return;
            }

            _updateInProcess = true;
            _updateTimer.Restart();
            await UpdateWorkbenches();
            _updateInProcess = false;
        }

        // PORTED_RVA: 0x4c3d088
        private bool UpdateFx()
        {
            if (!_fxInitialized)
            {
                StopFx();
                _fxInitialized = true;
            }

            if (FXStarted && !IsAnyWorkbenchWorking())
            {
                StopFx();
                return true;
            }

            if (!FXStarted && IsAnyWorkbenchWorking())
            {
                StartFx();
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x4c3d140
        private bool IsAnyWorkbenchWorking()
        {
            foreach (var workbench in MultiWorkbenchFurniture.Workbenches)
            {
                if (workbench.Working)
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x4c3d494
        private async IAwaiter<bool> UpdateWorkbenches()
        {
            foreach (var workbench in MultiWorkbenchFurniture.Workbenches)
            {
                await workbench.Update();
                await AsyncExtensions.WaitForConditionAsync(() => !workbench.UpdateInProcess);
            }

            OnUpdateWorkbenches();
            return true;
        }

        // PORTED_RVA: 0x4c3d560
        protected virtual bool OnUpdateWorkbenches()
        {
            return UpdateFx();
        }

        // PORTED_RVA: 0x4c3d564
        protected virtual void WorkbenchOnStarted(IWorkbench workbench)
        {
            StartFx();
            if (_workbenchStructureContainer.IsInWorkState != null)
            {
                _workbenchStructureContainer.IsInWorkState.State = 1;
            }
        }

        // PORTED_RVA: 0x4c3d61c
        protected virtual void WorkbenchOnStopped(IWorkbench workbench)
        {
            if (!IsAnyWorkbenchWorking())
            {
                StopFx();
            }
        }

        // PORTED_RVA: 0x4c3d12c
        private void StopFx()
        {
            FXStarted = false;
            OnStopFx();
        }

        // PORTED_RVA: 0x4c3d650
        protected virtual void OnStopFx()
        {
            foreach (var effect in _workbenchStructureContainer.WorkEffects)
            {
                effect.Stop();
            }

            foreach (var go in _workbenchStructureContainer.WorkInProgeressGameObjects)
            {
                go.SetSafeActive(false);
            }

            if (!Building.IsCommunicationBuilding())
            {
                SetEmission(0f);
            }

            if (_workbenchStructureContainer.IsInWorkState != null)
            {
                _workbenchStructureContainer.IsInWorkState.State = 0;
            }
        }

        // PORTED_RVA: 0x4c3d99c
        private void SetPropertyBlockToRenderers()
        {
            foreach (var renderer in _workbenchStructureContainer.Renderers)
            {
                renderer.SetPropertyBlock(_propertyBlock);
            }
        }

        // PORTED_RVA: 0x4c3dae0
        public virtual bool CheckUse(CharacterModel model = null)
        {
            return MultiWorkbenchFurniture.CheckToSelect(BattleController.BattleContext, Manager.Player.Character);
        }

        // PORTED_RVA: 0x4c3d47c
        protected void StartFx()
        {
            FXStarted = true;
            OnStartFx();
        }

        // PORTED_RVA: 0x4c3db5c
        protected virtual void OnStartFx()
        {
            foreach (var effect in _workbenchStructureContainer.WorkEffects)
            {
                effect.Play();
            }

            foreach (var go in _workbenchStructureContainer.WorkInProgeressGameObjects)
            {
                go.SetSafeActive(true);
            }

            _workbenchStructureContainer.DefaultMaterial.SetFloat(EmitValue, 1f);
            if (!Building.IsCommunicationBuilding())
            {
                SetEmission(1f);
            }
        }

        // PORTED_RVA: 0x4c3d914
        public void SetEmission(float value)
        {
            _propertyBlock.SetFloat(EmitValue, value);
            SetPropertyBlockToRenderers();
        }

        // PORTED_RVA: 0x4c3de0c
        protected override void OnDestroyGameObject()
        {
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4c3bb54
        public override void Dispose()
        {
            IsInitialized = false;
            if (MultiWorkbenchFurniture != null)
            {
                foreach (var workbench in MultiWorkbenchFurniture.Workbenches)
                {
                    workbench.Started -= WorkbenchOnStarted;
                    workbench.Stopped -= WorkbenchOnStopped;
                }
            }

            base.Dispose();
            OnDestroyGameObject();
        }
    }
}
