// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.SnowballCollisionLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.ThrowableItems;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using Core.Models.LocationActions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class SnowballCollisionLocationAction : LocationObjectAction<SnowballCollisionLocationActionDescription>
    {
        private readonly WeaponDescription _itemDescription;
        private readonly ThrowableItem _throwableItem;
        private readonly IReward _collisionReward;

        // PORTED_RVA: 0x45a7168
        public SnowballCollisionLocationAction(SnowballCollisionLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target) : base(description, context, owner, target)
        {
            _throwableItem = (ThrowableItem)owner;
            _itemDescription = context.References.Weapons[owner.LocationObjectId];
            _collisionReward = context.References.Rewards[Description.CharacterCollisionRewardId].Reward;
        }

        // PORTED_RVA: 0x45a73ec
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x45a73f0
        protected override void OnStart()
        {
            if (_target == null || _throwableItem.WasImpacted)
            {
                return;
            }

            CharacterModel targetCharacter = (CharacterModel)_target;
            RewardTarget(targetCharacter);
            CharacterModel owner = _throwableItem.GetProperty<CharacterModel>("owner");
            Arguments.Arguments arguments = Arguments.Arguments.GetFromPoolAndPrepare(_context.StandardArguments);
            arguments.AddDouble("damage", 0.0);
            arguments.AddEntity("character", owner);
            arguments.AddEntity("target", targetCharacter);
            arguments.AddDouble("cleanliness_penalty", 0.0);
            arguments.AddBool("impact_damage", true);
            _itemDescription.TargetReward.Award(targetCharacter, arguments);
            targetCharacter.AvatarDescription.TakeDamageReward.Award(targetCharacter, arguments);
            targetCharacter.Hit(0, owner.Position, BaseElementalAttackDescription.Instance, _itemDescription, 0, owner);
            _throwableItem.SetWasImpacted();
            arguments.Release();
        }

        // PORTED_RVA: 0x45a77e4
        private void RewardTarget(CharacterModel targetCharacter)
        {
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddEntity("player", _context.Player);
            arguments.AddEntity("location", _context.LocationModel);
            arguments.AddEntity("target", targetCharacter);
            _collisionReward.Award(targetCharacter, arguments);
            _itemDescription.SelfReward.Award(_context.Player.Character, arguments);
        }

        // PORTED_RVA: 0x45a79d8
        public override void Update(double deltaTime)
        {
            Complete();
        }

        // PORTED_RVA: 0x45a7a20
        protected override void Disposed()
        {
        }
    }
}
