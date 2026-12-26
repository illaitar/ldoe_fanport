// PORTED_CLASS: Assets.Core.Game.Battle.Builder.WorkbenchStructureController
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
    public class WorkbenchStructureController : BuilderStructureControllerBase, IUseTargetController, ITargetController, ILocationObjectTargetController
    {
        private bool _fxInitialized;
        private static readonly int EmitValue;
        private MaterialPropertyBlock _propertyBlock;
        private ITimer _updateTimer;
        private bool _updateInProcess;
        private WorkbenchStructureContainer _workbenchStructureContainer;
        private bool _emissionVisible;
        private bool _emissionStructureVisible;
        private bool _emissionHiddenByRoof;
        private bool _emissionIsDraft;

        // PORTED_RVA: 0x4c787d0
        public event Action<ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4c78930
        public WorkbenchFurnitureBuilding WorkbenchFurniture { get; protected set; }

        // PORTED_RVA: 0x4c78940
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4c78950
        public virtual ILocationObject LocationObject => WorkbenchFurniture;

        // PORTED_RVA: 0x4c78958
        public virtual float Radius => Container.UseCollider.radius;

        // PORTED_RVA: 0x4c7897c
        public virtual string ControllerTag => GetTag("workbench");

        // PORTED_RVA: 0x4c789c8
        public virtual Transform Transform => Container.UseTransform;

        // PORTED_RVA: 0x4c789e0
        public virtual Collider Collider => Container.Collider;

        // PORTED_RVA: 0x4c789f8
        public bool FXStarted { get; protected set; }

        // PORTED_RVA: 0x4c79f4c
        static WorkbenchStructureController()
        {
            EmitValue = Shader.PropertyToID("_EmitValue");
        }

        // PORTED_RVA: 0x4c79e7c
        public WorkbenchStructureController()
        {
            _updateTimer = EmptyTimer.Instance;
            _emissionVisible = true;
            _emissionStructureVisible = true;
        }

        // PORTED_RVA: 0x4c78a08
        protected override void OnInit()
        {
            _workbenchStructureContainer = (WorkbenchStructureContainer)Container;
            base.OnInit();
            _updateTimer = Manager.ModelView.Timers.BuildTimer(1.0, false);
            if (_workbenchStructureContainer.EmissionOverride != null)
            {
                _workbenchStructureContainer.EmissionOverride.Init(Manager.DayNightTimeManager);
                _workbenchStructureContainer.EmissionOverride.SetWorking(FXStarted);
            }

            UpdateEmissionVisibility();
            IsInitialized = true;
        }

        // PORTED_RVA: 0x4c78d00
        protected override async void OnAttach()
        {
            WorkbenchFurniture = (WorkbenchFurnitureBuilding)Building;
            WorkbenchFurniture.Workbench.Started += WorkbenchOnStarted;
            WorkbenchFurniture.Workbench.Stopped += WorkbenchOnStopped;
            await WorkbenchFurniture.Workbench.Update();
            UpdateFx();
        }

        // PORTED_RVA: 0x4c78da8
        protected override Vector3 OnUpdatePosition()
        {
            return Transform.position;
        }

        // PORTED_RVA: 0x4c78dd0
        public async void OnEnable()
        {
            _propertyBlock = new MaterialPropertyBlock();
            if (WorkbenchFurniture == null)
            {
                return;
            }

            await WorkbenchFurniture.Workbench.Update();
            UpdateFx();
        }

        // PORTED_RVA: 0x4c78e78
        protected virtual async void Update()
        {
            if (!IsInitialized || WorkbenchFurniture == null || !_updateTimer.IsCompleted || _updateInProcess)
            {
                return;
            }

            _updateInProcess = true;
            _updateTimer.Restart();
            await UpdateWorkbench();
            _updateInProcess = false;
        }

        // PORTED_RVA: 0x4c78f20
        private bool UpdateFx()
        {
            if (!_fxInitialized)
            {
                StopFx();
                _fxInitialized = true;
            }

            if (FXStarted && !IsWorkbenchWorking())
            {
                StopFx();
                return true;
            }

            if (!FXStarted && IsWorkbenchWorking())
            {
                StartFx();
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x4c7910c
        protected virtual bool IsWorkbenchWorking()
        {
            return WorkbenchFurniture.Workbench.Working;
        }

        // PORTED_RVA: 0x4c791b8
        private async IAwaiter<bool> UpdateWorkbench()
        {
            await WorkbenchFurniture.Workbench.Update();
            await AsyncExtensions.WaitForConditionAsync(() => !WorkbenchFurniture.Workbench.UpdateInProcess);
            OnUpdateWorkbench();
            return true;
        }

        // PORTED_RVA: 0x4c79280
        protected virtual bool OnUpdateWorkbench()
        {
            return UpdateFx();
        }

        // PORTED_RVA: 0x4c79284
        protected virtual void WorkbenchOnStarted(IWorkbench workbench)
        {
            StartFx();
            if (_workbenchStructureContainer.IsInWorkState != null)
            {
                _workbenchStructureContainer.IsInWorkState.State = 1;
            }
        }

        // PORTED_RVA: 0x4c79328
        protected virtual void WorkbenchOnStopped(IWorkbench workbench)
        {
            StopFx();
        }

        // PORTED_RVA: 0x4c78fa8
        private void StopFx()
        {
            FXStarted = false;
            OnStopFx();
            if (_workbenchStructureContainer.EmissionOverride != null)
            {
                _workbenchStructureContainer.EmissionOverride.SetWorking(false);
            }
        }

        // PORTED_RVA: 0x4c7932c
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

        // PORTED_RVA: 0x4c796cc
        private void SetPropertyBlockToRenderers()
        {
            foreach (var renderer in _workbenchStructureContainer.Renderers)
            {
                renderer.SetPropertyBlock(_propertyBlock);
            }
        }

        // PORTED_RVA: 0x4c79810
        public virtual bool CheckUse(CharacterModel model = null)
        {
            return WorkbenchFurniture.CheckToSelect(BattleController.BattleContext, Manager.Player.Character);
        }

        // PORTED_RVA: 0x4c79058
        protected void StartFx()
        {
            FXStarted = true;
            OnStartFx();
            if (_workbenchStructureContainer.EmissionOverride != null)
            {
                _workbenchStructureContainer.EmissionOverride.SetWorking(true);
            }
        }

        // PORTED_RVA: 0x4c7988c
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

            if (_workbenchStructureContainer.EmissionOverride == null)
            {
                _workbenchStructureContainer.DefaultMaterial.SetFloat(EmitValue, 1f);
            }

            if (!Building.IsCommunicationBuilding())
            {
                SetEmission(1f);
            }
        }

        // PORTED_RVA: 0x4c795f0
        public void SetEmission(float value)
        {
            if (_workbenchStructureContainer.EmissionOverride != null)
            {
                return;
            }

            _propertyBlock.SetFloat(EmitValue, value);
            SetPropertyBlockToRenderers();
        }

        // PORTED_RVA: 0x4c79b80
        public override void SetVisible(bool state)
        {
            _emissionVisible = state;
            base.SetVisible(state);
            UpdateEmissionVisibility();
        }

        // PORTED_RVA: 0x4c79ba0
        public override void HideStructure()
        {
            _emissionStructureVisible = false;
            base.HideStructure();
            UpdateEmissionVisibility();
        }

        // PORTED_RVA: 0x4c79bc0
        public override void TransparentStructure()
        {
            _emissionStructureVisible = false;
            base.TransparentStructure();
            UpdateEmissionVisibility();
        }

        // PORTED_RVA: 0x4c79be0
        public override void ShowStructure()
        {
            _emissionStructureVisible = true;
            base.ShowStructure();
            UpdateEmissionVisibility();
        }

        // PORTED_RVA: 0x4c79c04
        public override void SetDraft(bool value)
        {
            _emissionIsDraft = value;
            base.SetDraft(value);
            UpdateEmissionVisibility();
        }

        // PORTED_RVA: 0x4c79c24
        public override void HideByTheRoof(bool hide)
        {
            _emissionHiddenByRoof = hide;
            base.HideByTheRoof(hide);
            UpdateEmissionVisibility();
        }

        // PORTED_RVA: 0x4c79c44
        protected override void UpdateBrokenState(bool brokenState, bool immediate = false)
        {
            base.UpdateBrokenState(brokenState, immediate);
            UpdateEmissionVisibility();
        }

        // PORTED_RVA: 0x4c78c10
        private void UpdateEmissionVisibility()
        {
            if (_workbenchStructureContainer.EmissionOverride == null)
            {
                return;
            }

            bool visible = _emissionVisible
                && _emissionStructureVisible
                && !_emissionHiddenByRoof
                && !_emissionIsDraft
                && Building != null
                && !Building.IsBroken;

            _workbenchStructureContainer.EmissionOverride.SetVisible(visible);
        }

        // PORTED_RVA: 0x4c79c60
        protected override void OnDestroyGameObject()
        {
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4c79c80
        public override void Dispose()
        {
            IsInitialized = false;
            if (_workbenchStructureContainer.EmissionOverride != null)
            {
                _workbenchStructureContainer.EmissionOverride.Dispose();
            }

            if (WorkbenchFurniture != null)
            {
                WorkbenchFurniture.Workbench.Started -= WorkbenchOnStarted;
                WorkbenchFurniture.Workbench.Stopped -= WorkbenchOnStopped;
            }

            base.Dispose();
            OnDestroyGameObject();
        }
    }
}
