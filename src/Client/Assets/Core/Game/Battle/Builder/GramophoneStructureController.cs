// PORTED_CLASS: Assets.Core.Game.Battle.Builder.GramophoneStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class GramophoneStructureController : global::Assets.Core.Game.Battle.Builder.BuilderStructureControllerBase, global::Assets.Core.Game.Battle.Target.IUseTargetController, global::Assets.Core.Game.Battle.Target.ITargetController, global::Assets.Core.Game.Battle.Target.ILocationObjectTargetController, global::Assets.Core.Game.Battle.Builder.IUsedStructureController
    {
        private global::Assets.Core.Models.Builder.Building.WorkbenchFurnitureBuilding _gramophoneBuilding;
        private global::Assets.Core.Game.Battle.Builder.WorkbenchStructureContainer _workbenchStructureContainer;
        private global::Assets.Core.Manager.Audio.ISoundUnit _sound;
        private bool _fxStarted;
        private bool _init;

        // PORTED_RVA: 0x4c38d08
        // PORTED_RVA: 0x4c38db8
        public event global::System.Action<global::Assets.Core.Game.Battle.Target.ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4c38e68
        public global::Assets.Core.Models.Users.LocationObject.ILocationObject LocationObject => _gramophoneBuilding;

        // PORTED_RVA: 0x4c38e70
        public override global::UnityEngine.Collider UseCollider => Container.UseCollider;

        // PORTED_RVA: 0x4c38e88
        public float Radius => Container.UseCollider.radius;

        // PORTED_RVA: 0x4c38eac
        public string ControllerTag => IsSiege ? "furniture" : GetTag("totem");

        // PORTED_RVA: 0x4c38f24
        public global::UnityEngine.Transform Transform => Container.UseTransform;

        // PORTED_RVA: 0x4c38f3c
        // PORTED_RVA: 0x4c38f44
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4c38f4c
        public global::UnityEngine.Collider Collider => Container.Collider;

        // PORTED_RVA: 0x4c39860
        public GramophoneStructureController()
        {
        }

        // PORTED_RVA: 0x4c38f64
        protected override void OnInit()
        {
            base.OnInit();
            _workbenchStructureContainer = (global::Assets.Core.Game.Battle.Builder.WorkbenchStructureContainer)Container;
            IsInitialized = true;
        }

        // PORTED_RVA: 0x4c39030
        protected override void OnAttach()
        {
            _gramophoneBuilding = (global::Assets.Core.Models.Builder.Building.WorkbenchFurnitureBuilding)Building;
            _gramophoneBuilding.Workbench.Update();
            if (_gramophoneBuilding.Workbench is global::Assets.Core.Models.Builder.Workbench.GramophoneWorkbench gramophoneWorkbench)
            {
                gramophoneWorkbench.OnBuildingAttach();
            }

            _init = true;
            StopFx();
        }

        // PORTED_RVA: 0x4c39348
        public void OnEnable()
        {
            StopSound();
            _fxStarted = false;
        }

        // PORTED_RVA: 0x4c39418
        private void Update()
        {
            if (!_init)
            {
                return;
            }

            _gramophoneBuilding.Workbench.Update();
            if (!_gramophoneBuilding.IsBroken && _gramophoneBuilding.Workbench.Working)
            {
                if (!_fxStarted)
                {
                    StartFx();
                    _fxStarted = true;
                }

                return;
            }

            if (_fxStarted)
            {
                StopFx();
                _fxStarted = false;
            }
        }

        // PORTED_RVA: 0x4c39360
        private void StopSound()
        {
            if (_sound == null)
            {
                return;
            }

            _sound.Stop();
            _sound = null;
        }

        // PORTED_RVA: 0x4c39728
        void global::Assets.Core.Game.Battle.Builder.IUsedStructureController.StartFx()
        {
            StartFx();
        }

        // PORTED_RVA: 0x4c3972c
        void global::Assets.Core.Game.Battle.Builder.IUsedStructureController.StopFx()
        {
            StopFx();
        }

        // PORTED_RVA: 0x4c391bc
        private void StopFx()
        {
            foreach (var effect in _workbenchStructureContainer.WorkEffects)
            {
                effect.Stop();
            }

            _workbenchStructureContainer.DefaultMaterial.SetFloat("_EmitValue", 0f);
        }

        // PORTED_RVA: 0x4c39730
        public bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            return !IsSiege || !Building.IsBroken;
        }

        // PORTED_RVA: 0x4c3959c
        private void StartFx()
        {
            foreach (var effect in _workbenchStructureContainer.WorkEffects)
            {
                effect.Play();
            }

            _workbenchStructureContainer.DefaultMaterial.SetFloat("_EmitValue", 1f);
        }

        // PORTED_RVA: 0x4c397f0
        protected override void OnDestroyGameObject()
        {
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4c39810
        public override void Dispose()
        {
            IsInitialized = false;
            StopFx();
            StopSound();
            _init = false;
            base.Dispose();
            OnDestroyObject?.Invoke(this);
        }
    }
}
