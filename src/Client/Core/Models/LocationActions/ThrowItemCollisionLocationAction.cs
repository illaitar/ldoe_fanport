// PORTED_CLASS: Core.Models.LocationActions.ThrowItemCollisionLocationAction
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.ThrowableItems;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;

namespace Core.Models.LocationActions
{
    public class ThrowItemCollisionLocationAction : LocationObjectAction<SimpleLocationActionDescription>
    {
        private readonly WeaponDescription _itemDescription;
        private readonly ThrowableItem _throwableItem;

        // PORTED_RVA: 0x570b79c
        public ThrowItemCollisionLocationAction(
            SimpleLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target) : base(description, context, owner, target)
        {
            _throwableItem = (ThrowableItem)owner;
            context.References.Weapons.TryGetValue(owner.LocationObjectId, out _itemDescription);
        }

        // PORTED_RVA: 0x570b94c
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x570b950
        protected override void OnStart()
        {
            if (_itemDescription == null || _target == null)
            {
                return;
            }

            if (_throwableItem.WasImpacted)
            {
                return;
            }

            int collisionDamage = (int)_itemDescription.GetStat("collision_damage", _context.Player);
            CharacterModel targetCharacter = (CharacterModel)_target;
            int damage = AttackHelper.ApplyArmorReduction(collisionDamage, targetCharacter, _itemDescription);
            HitTarget(targetCharacter, damage);
            _throwableItem.SetWasImpacted();
        }

        // PORTED_RVA: 0x570ba58
        private void HitTarget(CharacterModel targetCharacter, int damage)
        {
            CharacterModel owner = _throwableItem.GetProperty<CharacterModel>("owner");
            Arguments arguments = Arguments.GetFromPool();
            arguments.AddDouble("damage", damage);
            arguments.AddEntity("player", _context.Player);
            arguments.AddEntity("location", _context.LocationModel);
            arguments.AddEntity("target", targetCharacter);
            arguments.AddDouble("cleanliness_penalty", 0.0);

            _itemDescription.TargetReward.Award(targetCharacter, arguments);
            targetCharacter.AvatarDescription.TakeDamageReward.Award(targetCharacter, arguments);

            int realDamage = targetCharacter.Hit(
                damage,
                owner.Position,
                BaseElementalAttackDescription.Instance,
                _itemDescription,
                0,
                owner,
                HitSource.None);

            arguments.AddDouble("real_damage", realDamage);
            _itemDescription.SelfReward.Award(_context.Player.Character, arguments);
            targetCharacter.ChangeArmorDurability(-(int)_itemDescription.TargetDurabilityPrice.Generate(_context.Player, arguments), true);

            if (targetCharacter.Id != _context.Player.Character.Id)
            {
                _context.AnalyticsManager.LocationsAnalyticsAggregatorController.TrackPlayerCustomDamageAndDealDamage("throwing_weapon", damage);
            }

            arguments.Release();
        }

        // PORTED_RVA: 0x570bfa8
        public override void Update(double deltaTime)
        {
            Complete();
        }

        // PORTED_RVA: 0x570bff0
        protected override void Disposed()
        {
        }
    }
}
