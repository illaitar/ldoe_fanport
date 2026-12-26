// PORTED_CLASS: Assets.Core.Game.Battle.Builder.TrapWireStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class TrapWireStructureController : global::Assets.Core.Game.Battle.Builder.BuilderStructureControllerBase
    {
        private bool _init;
        private double _lastPlayingTime;
        private int _workTriggerHash;
        private global::Assets.Core.Game.Battle.Builder.TrapWireStructureContainer _trapWireStructureContainer;
        private global::Assets.Core.Models.Builder.Building.TrapFurnitureBuilding _trapBuilding;
        private global::Assets.Core.Models.Arguments.Arguments _arguments;

        // PORTED_RVA: 0x4c4bdd0
        protected override void OnAttach()
        {
            _init = true;
            _lastPlayingTime = 0.0;
            _workTriggerHash = global::UnityEngine.Animator.StringToHash("work");
            _trapWireStructureContainer = (global::Assets.Core.Game.Battle.Builder.TrapWireStructureContainer)Container;
            _trapBuilding = (global::Assets.Core.Models.Builder.Building.TrapFurnitureBuilding)Building;
            _arguments = new global::Assets.Core.Models.Arguments.Arguments();
            _arguments.AddEntity("location", BuilderController.LocationModel);
            _arguments.Set<global::Assets.Core.Models.Entity.IEntity>("player", Manager.Player);
        }

        // PORTED_RVA: 0x4c4bfec
        public void OnTriggerEnter(global::UnityEngine.Collider other)
        {
            if (!_init)
            {
                return;
            }

            if (other.TryGetComponent<global::Assets.Core.Game.Battle.Character.CharacterController>(out var characterController))
            {
                var model = characterController.Model;
                if (model != null && !model.IsCompanion)
                {
                    ActivateTrap();
                    if (!model.IsDead)
                    {
                        _trapBuilding.CallEnter(model);
                    }
                }
            }
        }

        // PORTED_RVA: 0x4c4c1f8
        public void OnTriggerExit(global::UnityEngine.Collider other)
        {
            if (!_init)
            {
                return;
            }

            if (other.TryGetComponent<global::Assets.Core.Game.Battle.Character.CharacterController>(out var characterController))
            {
                var model = characterController.Model;
                if (model != null && !model.IsDead && !model.IsCompanion)
                {
                    _trapBuilding.CallExit(model);
                }
            }
        }

        // PORTED_RVA: 0x4c4c0bc
        private void ActivateTrap()
        {
            if (Manager.Player.TimeNow <= _lastPlayingTime + 0.7)
            {
                return;
            }

            ShowFx();
            _trapBuilding.GetDescription().UseReward.Award(_trapBuilding, _arguments);
            _lastPlayingTime = Manager.Player.TimeNow;
        }

        // PORTED_RVA: 0x4c4c2c0
        private void ShowFx()
        {
            _trapWireStructureContainer.Animator.SetTrigger(_workTriggerHash);
            Manager.SoundManager.PlaySound(StructureView.LootSound, Container.Transform);
        }

        // PORTED_RVA: 0x4c4c328
        protected override void OnDestroyGameObject()
        {
            _init = false;
        }

        // PORTED_RVA: 0x4c4c330
        public TrapWireStructureController()
        {
        }
    }
}
