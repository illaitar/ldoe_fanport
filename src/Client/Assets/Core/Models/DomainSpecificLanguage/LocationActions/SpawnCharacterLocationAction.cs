// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.SpawnCharacterLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class SpawnCharacterLocationAction : LocationActionBase<SpawnCharacterLocationActionDescription>
    {
        private readonly BattleContext _context;
        private readonly ILocationObject _shell;

        // PORTED_RVA: 0x45a7a24
        public SpawnCharacterLocationAction(SpawnCharacterLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target) : base(description, context, owner, target)
        {
            _context = context;
            _shell = target;
        }

        // PORTED_RVA: 0x45a7abc
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x45a7ac0
        protected override void OnStart()
        {
            Characters.Characters characters = _context.LocationModel.Get<Characters.Characters>("characters");
            Vector3 position = _shell.GetProperty<Vector3Property>("position").Value;
            Vector3 rotation = _shell.GetProperty<Vector3Property>("rotation").Value;
            CharacterModel character = characters.AddAvatar(Description.Avatar, position, _context.LocationModel, _context.Player, rotation.y, string.Empty);
            if (!string.IsNullOrEmpty(Description.Behaviour))
            {
                character.SetBehaviour(Description.Behaviour);
            }

            character.InitPosition();
        }

        // PORTED_RVA: 0x45a7d68
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x45a7d6c
        protected override void Disposed()
        {
        }
    }
}
