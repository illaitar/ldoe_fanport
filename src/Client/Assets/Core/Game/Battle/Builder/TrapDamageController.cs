// PORTED_CLASS: Assets.Core.Game.Battle.Builder.TrapDamageController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class TrapDamageController : global::Assets.Core.Game.ControllerBase
    {
        private readonly global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Characters.CharacterModel> _characters = new global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Characters.CharacterModel>();
        private global::Assets.Core.Models.Builder.Building.Views.StructureView _structureView;
        private global::Assets.Core.Models.Builder.Building.TrapFurnitureBuilding _building;
        private bool _inited;
        private global::Assets.Core.Models.Arguments.Arguments _arguments;
        private global::Assets.Core.Manager.GameManager _manager;

        // PORTED_RVA: 0x4c4ab88
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.Builder.Building.Views.StructureView structureView, global::Assets.Core.Models.Builder.Building.TrapFurnitureBuilding building, global::Assets.Core.Game.Battle.Builder.BuilderController builder)
        {
            if (_inited)
            {
                return;
            }

            _manager = manager;
            _inited = true;
            _building = building;
            _structureView = structureView;
            _arguments = new global::Assets.Core.Models.Arguments.Arguments();
            _arguments.AddEntity("player", _manager.Player);
            _arguments.Set<global::Assets.Core.Models.Entity.IEntity>("location", builder.LocationModel);
        }

        // PORTED_RVA: 0x4c4acd4
        public void OnTriggerEnter(global::UnityEngine.Collider other)
        {
            if (!_inited || _building.IsBroken)
            {
                return;
            }

            var trigger = other.GetComponent<global::Assets.Core.Game.Battle.Target.DoorTriggerController>();
            if (trigger == null)
            {
                return;
            }

            var character = trigger.CharacterModel;
            if (character == null || character.IsDead || character.IsCompanion)
            {
                return;
            }

            _characters.Add(character);
            _building.CallEnter(character);
            int damage = (int)_structureView.DamageTrap.Generate(_manager.Player, _arguments);
            character.Hit(
                damage,
                CachedTransform.position,
                global::Assets.Core.Models.ElementalDamageRules.BaseElementalAttackDescription.Instance,
                null,
                0,
                null,
                default,
                false,
                null,
                _building.Id,
                _building.Id);
            _building.GetDescription().OnCharacterEnterReward.Award(character, _arguments);
            _building.GetDescription().UseReward.Award(_building, _arguments);
        }

        // PORTED_RVA: 0x4c4afac
        public void OnDisable()
        {
            foreach (var character in _characters)
            {
                if (!character.IsDead)
                {
                    _building.GetDescription().OnCharacterExitReward.Award(character, _arguments);
                }
            }

            _characters.Clear();
        }

        // PORTED_RVA: 0x4c4b1f4
        public void OnTriggerExit(global::UnityEngine.Collider other)
        {
            if (!_inited || _building.IsBroken)
            {
                return;
            }

            var trigger = other.GetComponent<global::Assets.Core.Game.Battle.Target.DoorTriggerController>();
            if (trigger == null)
            {
                return;
            }

            var character = trigger.CharacterModel;
            if (character == null || character.IsDead || character.IsCompanion)
            {
                return;
            }

            _characters.Remove(character);
            _building.CallExit(character);
            _building.GetDescription().OnCharacterExitReward.Award(character, _arguments);
        }

        // PORTED_RVA: 0x4c4b388
        public override void Dispose()
        {
            if (_inited)
            {
                _inited = false;
            }
        }

        // PORTED_RVA: 0x4c4b398
        public TrapDamageController()
        {
        }
    }
}
