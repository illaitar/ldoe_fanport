// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ProjectileDamageLocationAction
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Items;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ProjectileDamageLocationAction : LocationActionBase<ProjectileDamageLocationActionDescription>
    {
        private readonly BattleContext _context;
        private readonly LocationObjectModel _projectile;
        private readonly CharacterModel _target;
        private readonly WeaponDescription _weaponDescription;
        private readonly Vector3 _sourcePosition;
        private readonly int _hitState;
        private readonly CharacterModel _enemyCharacter;

        // PORTED_RVA: 0x45901fc
        public ProjectileDamageLocationAction(ProjectileDamageLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _projectile = (LyingObjectModel)owner;
            if (_projectile.TryGetProperty("owner", out NonSerializableProperty<CharacterModel> ownerProp))
            {
                _enemyCharacter = ownerProp.Value;
            }

            _target = (CharacterModel)target;
            string itemId = _projectile.Description.Components.Get<StackComponentDescription>("stack").GetStack().Id;
            WeaponItemDescription weaponItem = _context.References.Items.Get<WeaponItemDescription>(itemId);
            _weaponDescription = _context.References.Weapons[weaponItem.WeaponId];
            _sourcePosition = owner.GetProperty<Vector3Property>("position").Value;
            int hitStateIndex = _weaponDescription.HitStates.GetCurrentHitState();
            _hitState = _weaponDescription.HitStates.HitStates[hitStateIndex];
        }

        // PORTED_RVA: 0x459063c
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4590640
        protected override void OnStart()
        {
            HitTarget(Description.Damage);
            RemoveProjectile();
            Complete();
        }

        // PORTED_RVA: 0x45906b4
        private void HitTarget(int damage)
        {
            Arguments.Arguments arguments = Arguments.Arguments.GetFromPool();
            arguments.AddDouble("damage", damage);
            arguments.AddEntity("player", _context.Player);
            arguments.AddEntity("location", _context.LocationModel);
            arguments.AddEntity("target", _target);
            arguments.AddDouble("cleanliness_penalty", _weaponDescription.CleanlinessPenalty.Generate(_context.Player));
            _weaponDescription.TargetReward.Award(_target, arguments);
            _target.AvatarDescription.TakeDamageReward.Award(_target, arguments);
            _target.Hit(damage, _sourcePosition, _enemyCharacter.ElementalAttack, _weaponDescription, _hitState, _enemyCharacter, HitSource.Enemy);
            int armorLoss = (int)_weaponDescription.TargetDurabilityPrice.Generate(_context.Player, arguments);
            _target.ChangeArmorDurability(-armorLoss);
            arguments.Release();
        }

        // PORTED_RVA: 0x4590ac4
        private void RemoveProjectile()
        {
            string index = _context.LocationModel.LocationObjects.GetIndex(_projectile);
            _context.LocationModel.LocationObjects.RemoveItem(index);
        }

        // PORTED_RVA: 0x4590b60
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4590b64
        protected override void Disposed()
        {
        }
    }
}
