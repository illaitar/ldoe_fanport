// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.UseCharacterLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class UseCharacterLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        protected readonly BattleContext _context;
        private readonly CharacterModel _ownerCharacter;
        private readonly CharacterModel _targetCharacter;

        public CharacterModel OwnerCharacter
        {
            // PORTED_RVA: 0x45c0798
            get => _ownerCharacter;
        }

        public CharacterModel TargetCharacter
        {
            // PORTED_RVA: 0x45c07a0
            get => _targetCharacter;
        }

        // PORTED_RVA: 0x45c07a8
        public UseCharacterLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _ownerCharacter = (CharacterModel)owner;
            _targetCharacter = (CharacterModel)target;
        }

        // PORTED_RVA: 0x45c08c0
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x45c08c4
        protected override void OnStart()
        {
            Vector3 direction = _targetCharacter.Position - _ownerCharacter.Position;
            _ownerCharacter.SetRotation(direction.normalized.RotationVector());
            _ownerCharacter.States.Deactivate("default");
            _ownerCharacter.States.Deactivate("player_stealth");
            Complete();
        }

        // PORTED_RVA: 0x45c0b6c
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x45c0b70
        protected override void Disposed()
        {
            _ownerCharacter.States.Activate("default");
        }
    }
}
