// PORTED_CLASS: Assets.Core.Game.Battle.Location.Bunker.Traps.HangedMeatTrapController
using System.Collections.Generic;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Traps;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Bunker.Traps
{
    public class HangedMeatTrapController : TypedTrapControllerBase<TriggerTrapDescription>
    {
        public HangedMeatTrapContainer Container;
        private Arguments _arguments;

        // PORTED_RVA: 0x4b86cc0
        public override void Init(GameManager manager, BattleController battleController, LocationModel location, TrapDescription trapDescription, string requirementId)
        {
            base.Init(manager, battleController, location, trapDescription, requirementId);
            Container.HangedMeatController.OnEnter += OnCharacterEnter;
            Container.HangedMeatController.OnExit += OnCharacterExit;
            _arguments = new Arguments();
            _arguments.Set<IEntity>("player", Manager.Player);
        }

        // PORTED_RVA: 0x4b86e78
        private void OnCharacterEnter(Collider other)
        {
            PlaySound();
            DoorTriggerController component = other.GetComponent<DoorTriggerController>();
            Arguments arguments = new Arguments();
            arguments.AddEntity("location", BattleController.Location);
            if (CheckOnTrigger(component) && Description.TargetEnterRequirement.Check(component.CharacterModel, arguments))
            {
                Description.TargetEnterReward.Award(component.CharacterModel, arguments);
                Damage(component.CharacterModel);
            }
        }

        // PORTED_RVA: 0x4b870a0
        private void PlaySound()
        {
            string soundId = Manager.References.TrapsView[Description.Id].SoundId;
            Manager.SoundManager.PlaySound(soundId, CachedTransform);
        }

        // PORTED_RVA: 0x4b87150
        private void Damage(CharacterModel character)
        {
            if (!CheckEquipToProtect(character.Equip, new List<string>(), out IDictionary<string, IInventoryStack> foundEquips) || !EquipReceiveDamage(character, 0, new List<string>(), foundEquips, false))
            {
                CharacterReceiveDamage(character, (int)Description.Damage.Generate(Location, _arguments), Description.Id);
            }
        }

        // PORTED_RVA: 0x4b88134
        private void OnCharacterExit(Collider other)
        {
            DoorTriggerController component = other.GetComponent<DoorTriggerController>();
            Arguments arguments = new Arguments();
            arguments.AddEntity("location", BattleController.Location);
            if (CheckOnTrigger(component) && Description.TargetExitRequirement.Check(component.CharacterModel, arguments))
            {
                Description.TargetExitReward.Award(component.CharacterModel, arguments);
            }
        }

        // PORTED_RVA: 0x4b88348
        public override void Dispose()
        {
            Container.HangedMeatController.OnEnter -= OnCharacterEnter;
            Container.HangedMeatController.OnExit -= OnCharacterExit;
        }

        // PORTED_RVA: 0x4b88434
        public HangedMeatTrapController()
        {
        }
    }
}
