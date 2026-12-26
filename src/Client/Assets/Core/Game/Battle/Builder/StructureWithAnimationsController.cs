// PORTED_CLASS: Assets.Core.Game.Battle.Builder.StructureWithAnimationsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;

namespace Assets.Core.Game.Battle.Builder
{
    public class StructureWithAnimationsController : global::Assets.Core.Game.Battle.Builder.BuilderStructureControllerBase, global::Assets.Core.Game.Battle.Target.IUseTargetController, global::Assets.Core.Game.Battle.Target.ITargetController, global::Assets.Core.Game.Battle.Target.ILocationObjectTargetController, global::Assets.Core.Game.Battle.Builder.IUsedStructureController
    {
        private global::Assets.Core.Game.Battle.Builder.StructureWitAnimationContainer _structureWitAnimationContainer;
        private global::UnityEngine.Coroutine _updateWorkbenchCoroutine;
        private readonly global::UnityEngine.YieldInstruction _secondWait;

        // PORTED_RVA: 0x4c46d3c
        // PORTED_RVA: 0x4c46dec
        public event global::System.Action<global::Assets.Core.Game.Battle.Target.ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4c46e9c
        // PORTED_RVA: 0x4c46ea4
        public global::Assets.Core.Models.Builder.Building.ShredderBuilding ShredderBuilding { get; protected set; }

        // PORTED_RVA: 0x4c46eac
        public global::Assets.Core.Models.Users.LocationObject.ILocationObject LocationObject => ShredderBuilding;

        // PORTED_RVA: 0x4c46eb4
        public override global::UnityEngine.Collider UseCollider => Container.UseCollider;

        // PORTED_RVA: 0x4c46ecc
        public float Radius => Container.UseCollider.radius;

        // PORTED_RVA: 0x4c46ef0
        public string ControllerTag => IsSiege ? "furniture" : GetTag("structure_with_animation");

        // PORTED_RVA: 0x4c46f68
        public global::UnityEngine.Transform CachedTarget => Container.UseTransform;

        // PORTED_RVA: 0x4c46f80
        public global::UnityEngine.Transform Transform => Container.UseTransform;

        // PORTED_RVA: 0x4c46f98
        // PORTED_RVA: 0x4c46fa0
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4c46fa8
        public global::UnityEngine.Collider Collider => Container.Collider;

        // PORTED_RVA: 0x4c47950
        public StructureWithAnimationsController()
        {
            _secondWait = new global::UnityEngine.WaitForSeconds(1f);
        }

        // PORTED_RVA: 0x4c46fc0
        protected override void OnInit()
        {
            base.OnInit();
            _structureWitAnimationContainer = (global::Assets.Core.Game.Battle.Builder.StructureWitAnimationContainer)Container;
            _structureWitAnimationContainer.EnterAreaAnimationController.Init();
            IsInitialized = true;
        }

        // PORTED_RVA: 0x4c470ac
        protected override async void OnAttach()
        {
            ShredderBuilding = (global::Assets.Core.Models.Builder.Building.ShredderBuilding)Building;
            await ShredderBuilding.Workbench.Update();
            _structureWitAnimationContainer.EnterAreaAnimationController.SetActive(ShredderBuilding.Workbench.Working);
            ShredderBuilding.Workbench.Started += WorkbenchOnStarted;
            ShredderBuilding.Workbench.Stopped += WorkbenchOnStopped;
            UpdateFx();
        }

        // PORTED_RVA: 0x4c47154
        private void WorkbenchOnStarted(global::Assets.Core.Models.Builder.Workbench.IWorkbench workbench)
        {
            _updateWorkbenchCoroutine = StartCoroutine(UpdateWorkbench());
            StartFx();
        }

        // PORTED_RVA: 0x4c47384
        private void WorkbenchOnStopped(global::Assets.Core.Models.Builder.Workbench.IWorkbench workbench)
        {
            StopFx();
            if (_updateWorkbenchCoroutine != null)
            {
                StopCoroutine(_updateWorkbenchCoroutine);
            }

            _structureWitAnimationContainer.EnterAreaAnimationController.SetActive(ShredderBuilding.Workbench.Working);
        }

        // PORTED_RVA: 0x4c47590
        public async void OnEnable()
        {
            if (ShredderBuilding == null)
            {
                return;
            }

            await ShredderBuilding.Workbench.Update();
            _structureWitAnimationContainer.EnterAreaAnimationController.SetActive(ShredderBuilding.Workbench.Working);
            UpdateFx();
        }

        // PORTED_RVA: 0x4c47638
        private void UpdateFx()
        {
            if (ShredderBuilding.Workbench.Working)
            {
                StartFx();
            }
            else
            {
                WorkbenchOnStopped(null);
            }
        }

        // PORTED_RVA: 0x4c4718c
        private global::System.Collections.IEnumerator UpdateWorkbench()
        {
            while (true)
            {
                yield return ShredderBuilding.Workbench.Update().WaitByRoutine();
                yield return global::Assets.Core.Extensions.AsyncExtensions.WaitForConditionAsync(() => !ShredderBuilding.Workbench.UpdateInProcess).WaitByRoutine();
                _structureWitAnimationContainer.EnterAreaAnimationController.SetActive(ShredderBuilding.Workbench.Working);
                yield return _secondWait;
            }
        }

        // PORTED_RVA: 0x4c476c8
        void global::Assets.Core.Game.Battle.Builder.IUsedStructureController.StartFx()
        {
            StartFx();
        }

        // PORTED_RVA: 0x4c476cc
        void global::Assets.Core.Game.Battle.Builder.IUsedStructureController.StopFx()
        {
            StopFx();
        }

        // PORTED_RVA: 0x4c471f8
        private void StartFx()
        {
            foreach (var effect in _structureWitAnimationContainer.WorkEffects)
            {
                effect.Play();
            }

            _structureWitAnimationContainer.DefaultMaterial.SetFloat("_EmitValue", 1f);
        }

        // PORTED_RVA: 0x4c47404
        private void StopFx()
        {
            foreach (var effect in _structureWitAnimationContainer.WorkEffects)
            {
                effect.Stop();
            }

            _structureWitAnimationContainer.DefaultMaterial.SetFloat("_EmitValue", 0f);
        }

        // PORTED_RVA: 0x4c476d0
        public bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            return !IsSiege || !Building.IsBroken;
        }

        // PORTED_RVA: 0x4c47790
        protected override void OnDestroyGameObject()
        {
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4c477b0
        public override void Dispose()
        {
            IsInitialized = false;
            if (_updateWorkbenchCoroutine != null)
            {
                StopCoroutine(_updateWorkbenchCoroutine);
            }

            StopFx();
            _structureWitAnimationContainer.EnterAreaAnimationController.SetActive(false);
            _structureWitAnimationContainer.EnterAreaAnimationController.Dispose();
            if (ShredderBuilding != null)
            {
                ShredderBuilding.Workbench.Started -= WorkbenchOnStarted;
                ShredderBuilding.Workbench.Stopped -= WorkbenchOnStopped;
            }

            base.Dispose();
            OnDestroyObject?.Invoke(this);
        }
    }
}
