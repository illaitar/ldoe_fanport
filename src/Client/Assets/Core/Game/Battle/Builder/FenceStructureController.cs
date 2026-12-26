// PORTED_CLASS: Assets.Core.Game.Battle.Builder.FenceStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class FenceStructureController : global::Assets.Core.Game.Battle.Builder.BushStructureController, global::Assets.Core.Game.Battle.Target.IUseTargetController, global::Assets.Core.Game.Battle.Target.ITargetController, global::Assets.Core.Game.Battle.Target.ILocationObjectTargetController
    {
        private global::Assets.Core.Game.Battle.Builder.FenceStructureContainer _fenceStructureContainer;

        // PORTED_RVA: 0x4c362e0
        public event global::System.Action<global::Assets.Core.Game.Battle.Target.ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4c36440
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4c36450
        public global::Assets.Core.Models.Users.LocationObject.ILocationObject LocationObject
        {
            get => Building;
        }

        // PORTED_RVA: 0x4c36458
        public override global::UnityEngine.Collider UseCollider
        {
            get => Container.Collider;
        }

        // PORTED_RVA: 0x4c36470
        public float Radius
        {
            get => Container.UseCollider.radius;
        }

        // PORTED_RVA: 0x4c36494
        public global::UnityEngine.Transform Transform
        {
            get => Container.UseTransform;
        }

        // PORTED_RVA: 0x4c364ac
        public global::UnityEngine.Collider Collider
        {
            get => Container.Collider;
        }

        // PORTED_RVA: 0x4c364c4
        public string ControllerTag
        {
            get
            {
                if (!IsSiege && Building.IsBroken)
                {
                    return "disassemble_building";
                }

                return "furniture";
            }
        }

        // PORTED_RVA: 0x4c365a8
        protected override void OnInit()
        {
            base.OnInit();
            _fenceStructureContainer = (global::Assets.Core.Game.Battle.Builder.FenceStructureContainer)Container;
            IsInitialized = true;
        }

        // PORTED_RVA: 0x4c36678
        public bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            if (Building.IsBroken)
            {
                return false;
            }

            return Building.CheckToSelect(BattleController.BattleContext, Manager.Player.Character);
        }

        // PORTED_RVA: 0x4c367cc
        public override void Dispose()
        {
            IsInitialized = false;
            base.Dispose();
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4c36808
        protected override void OnPipeTypeApplied(global::Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models.PipeType pipeType)
        {
            base.OnPipeTypeApplied(pipeType);
            var extraSettings = ((global::Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Containers.WallPipeTypes)_fenceStructureContainer.BushTypes).GetExtraSettings(pipeType);
            _fenceStructureContainer.MinimapMeshRenderer.enabled = pipeType != global::Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models.PipeType.None;
            if (extraSettings.MinimapMesh != null)
            {
                _fenceStructureContainer.MinimapMeshFilter.mesh = extraSettings.MinimapMesh;
            }

            for (int i = 0; i < _fenceStructureContainer.PipeColliders.Count; i++)
            {
                var pipeCollider = _fenceStructureContainer.PipeColliders[i];
                if (i < extraSettings.Colliders.Count)
                {
                    pipeCollider.enabled = true;
                    pipeCollider.center = extraSettings.Colliders[i].Center;
                    pipeCollider.size = extraSettings.Colliders[i].Size;
                }
                else
                {
                    pipeCollider.enabled = false;
                }
            }

            for (int i = 0; i < _fenceStructureContainer.PipeObstacles.Count; i++)
            {
                var pipeObstacle = _fenceStructureContainer.PipeObstacles[i];
                if (i < extraSettings.Colliders.Count)
                {
                    pipeObstacle.enabled = true;
                    pipeObstacle.center = extraSettings.Colliders[i].Center;
                    pipeObstacle.size = extraSettings.Colliders[i].Size;
                }
                else
                {
                    pipeObstacle.enabled = false;
                }
            }

            for (int i = 0; i < _fenceStructureContainer.AttackColliders.Count; i++)
            {
                var attackCollider = _fenceStructureContainer.AttackColliders[i];
                if (extraSettings.AttackColliders != null && i < extraSettings.AttackColliders.Count)
                {
                    attackCollider.enabled = true;
                    attackCollider.center = extraSettings.AttackColliders[i].Center;
                    attackCollider.size = extraSettings.AttackColliders[i].Size;
                }
                else
                {
                    attackCollider.enabled = false;
                }
            }

            if (Building != null && Building.IsBroken)
            {
                UpdateBrokenState(true, true);
            }
        }

        // PORTED_RVA: 0x4c36cb4
        public FenceStructureController()
        {
        }
    }
}
