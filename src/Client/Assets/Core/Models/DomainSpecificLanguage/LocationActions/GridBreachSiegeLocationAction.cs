// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.GridBreachSiegeLocationAction
using System;
using Assets.Core.Models.Avatar.View;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.Resources;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class GridBreachSiegeLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private const int DefaultTrapDamage = 5;
        private readonly AvatarViewDescription _avatarViewDescription;
        private readonly StructureView _structureView;
        private readonly WeaponDescription _weaponDescription;
        private readonly IResource _health;
        private readonly IState _cancelled;
        private readonly Arguments.Arguments _arguments;
        private double _seconds;

        // PORTED_RVA: 0x4563400
        // PORTED_RVA: 0x456349c
        public event Action Attack;

        public IBuilding Building
        {
            // PORTED_RVA: 0x4563538
            get;
        }

        public CharacterModel Character
        {
            // PORTED_RVA: 0x4563540
            get;
        }

        // PORTED_RVA: 0x4563548
        public GridBreachSiegeLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            Building = (IBuilding)target;
            Character = (CharacterModel)owner;
            _avatarViewDescription = context.References.AvatarsView[Character.AvatarDescription.Id];
            _structureView = GetStructureView(context);
            _weaponDescription = Character.Weapon;
            _health = Character.Stats["health"];
            _cancelled = Character.States["cancel_action"];
            _arguments = new Arguments.Arguments();
            _arguments.AddEntity("player", context.Player);
            _arguments.Set("location", context.LocationModel);
        }

        // PORTED_RVA: 0x4563918
        private StructureView GetStructureView(BattleContext context)
        {
            string id = Building.Description.Id;
            if (context.References.GradesViews.TryGetValue(id, out StructureView view))
            {
                return view;
            }

            return context.References.FurnitureViews[id];
        }

        // PORTED_RVA: 0x4563b8c
        protected override void OnInit()
        {
            LookAtTarget();
            _seconds = _weaponDescription.AttackDamageTime;
            _cancelled.Changed += OnCancelled;
        }

        // PORTED_RVA: 0x4563f04
        private void OnCancelled(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x4563f4c
        protected override void OnStart()
        {
            CallAttack();
        }

        // PORTED_RVA: 0x4563c9c
        private void LookAtTarget()
        {
            var position = Building.GetProperty<global::Assets.Core.Models.Property.IPrimitiveProperty<UnityEngine.Vector3>>("position").Value;
            var direction = (position - Character.Position).normalized;
            Character.SetRotation(direction.RotationVector());
        }

        // PORTED_RVA: 0x4563f84
        public override void Update(double deltaTime)
        {
            if (Building.IsBroken || _health.GetAmount() <= 0.0)
            {
                Complete();
                return;
            }

            _seconds -= deltaTime;
            if (_seconds > 0.0)
            {
                return;
            }

            Building.DamageBuilding(Context.Player, Context.LocationModel, _avatarViewDescription.WallDamage, false, "grid_breach_zombie", string.Empty);

            if (!Building.IsBroken)
            {
                int trapDamage = GetTrapDamage();
                if (trapDamage > 0)
                {
                    Character.Hit(
                        trapDamage,
                        Character.Position,
                        BaseElementalAttackDescription.Instance,
                        null,
                        0,
                        null,
                        HitSource.Trap,
                        false,
                        null,
                        Building.Description.Id);
                }
            }

            _seconds = _weaponDescription.AttackDamageTime + _weaponDescription.AttackEndingTime;
            if (!Building.IsBroken && _health.GetAmount() > 0.0)
            {
                CallAttack();
            }
            else
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x4564568
        private int GetTrapDamage()
        {
            int damage = (int)_structureView.DamageTrap.Generate(Context.Player, _arguments);
            if (damage == -1)
            {
                return 0;
            }

            return damage == 0 ? DefaultTrapDamage : damage;
        }

        // PORTED_RVA: 0x4563f68
        private void CallAttack()
        {
            Attack?.Invoke();
        }

        // PORTED_RVA: 0x4564664
        protected override void Completed()
        {
        }

        // PORTED_RVA: 0x4564668
        protected override void Disposed()
        {
            _cancelled.Changed -= OnCancelled;
            _arguments.Clear();
        }
    }
}
