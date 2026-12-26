// PORTED_CLASS: Assets.Core.Game.Battle.Pets.PetDogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Core.Game.Battle.Pets
{
    public class PetDogController : global::Assets.Core.Game.Battle.Character.CharacterController
    {
        private readonly int _genderAnimatorBoolId = Animator.StringToHash("isFemale");
        private double _timer;
        private Player _player;
        private bool _prevDriveState;
        private DogBodyPartsController _bodyPartsController;

        // PORTED_RVA: 0x4a7ec94
        protected override void OnInit()
        {
            base.OnInit();
            _player = _manager.Player;
            _bodyPartsController = new DogBodyPartsController(_manager, Model, CharacterContainer.MeshRenderer);
            _bodyPartsController.Activate();

            if (!Model.Inventories.IsEmpty())
            {
                PetInventoryStack stack = (PetInventoryStack)Model.Inventories.InventoryParts[0].Cells[0].Stack;
                Model.SetName(stack.Name);
            }

            if (Model.Stats.ContainsKey("pet_energy_show"))
            {
                _battleController.BattleUiController.FollowStats.AttachDog(CharacterContainer.NeckTransform);
            }

            CharacterContainer.Animator.SetBool(_genderAnimatorBoolId, Model.Stats["dog_gender"].GetAmount() > 0.0);
        }

        // PORTED_RVA: 0x4a7f1e0
        protected override void OnUpdate()
        {
            base.OnUpdate();
            bool driveActivated = _player.Character.States["drive"].Activated;
            if (_prevDriveState == driveActivated)
            {
                if (!_battleController.IsHome)
                {
                    return;
                }
                if (_manager.TsNow.Now - _timer <= 7.0)
                {
                    return;
                }
            }

            _timer = _manager.TsNow.Now;
            if (!NavMesh.SamplePosition(Model.Position, out NavMeshHit hit, 0.05f, -1))
            {
                if (NavMesh.SamplePosition(Model.Position, out hit, 5f, -1))
                {
                    Model.SetPosition(new Vector3(hit.position.x, Model.Position.y, hit.position.z), true, false, true);
                }
            }

            _prevDriveState = driveActivated;
        }

        // PORTED_RVA: 0x4a7f534
        public override void Dispose()
        {
            if (Model.Stats.ContainsKey("pet_energy_show"))
            {
                _battleController.BattleUiController.FollowStats.DetachDog();
            }
            _bodyPartsController.Deactivate();
            base.Dispose();
        }

        // PORTED_RVA: 0x4a7f63c
        public PetDogController()
        {
        }
    }
}
