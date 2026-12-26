// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.AttackWallLocationAction
using System;
using Assets.Core.Models.Avatar.View;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.Property;
using Assets.Core.Models.Resources;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class AttackWallLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private readonly BattleContext _context;
        private readonly IResource _health;
        private readonly IBuilding _building;
        private readonly StructureView _structureView;
        private readonly AvatarViewDescription _avatarViewDescription;
        private readonly IState _cancelled;
        private double _seconds;
        private Arguments.Arguments _arguments;

        // PORTED_RVA: 0x45204c8
        // PORTED_RVA: 0x4520564
        public event Action AttackWall;

        public WeaponDescription WeaponDescription
        {
            // PORTED_RVA: 0x4520600
            get;
            // PORTED_RVA: 0x4520608
            private set;
        }

        // PORTED_RVA: 0x4520610
        public CharacterModel Character { get; }

        // PORTED_RVA: 0x4520618
        public AttackWallLocationAction(
            SimpleLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            Character = (CharacterModel)owner;
            _building = (IBuilding)target;
            _structureView = GetStructureView(context);
            _avatarViewDescription = context.References.AvatarsView[Character.AvatarDescription.Id];
            _health = Character.Stats["health"];
            _cancelled = Character.States["cancel_action"];
            _arguments = new Arguments.Arguments();
            _arguments.AddEntity("player", _context.Player);
            _arguments.Set("location", _context.LocationModel);
        }

        // PORTED_RVA: 0x4520c5c
        protected override void OnInit()
        {
            Character.States.Deactivate("default");
            WeaponDescription = Character.Weapon;
            _seconds = WeaponDescription.AttackDamageTime;
            LookAtTarget();
            _cancelled.Changed += OnCancelled;
            Character.States.Deactivate("player_stealth");
        }

        // PORTED_RVA: 0x45209e8
        private StructureView GetStructureView(BattleContext context)
        {
            string id = _building.Description.Id;
            if (context.References.GradesViews.TryGetValue(id, out StructureView view))
            {
                return view;
            }

            return context.References.FurnitureViews[id];
        }

        // PORTED_RVA: 0x4520eb4
        private void LookAtTarget()
        {
            Vector3 direction = (_building.GetProperty<IPrimitiveProperty<Vector3>>("position").Value - Character.Position).normalized;
            Character.SetLookAngle(direction.RotationVector());
        }

        // PORTED_RVA: 0x452111c
        protected override void OnStart()
        {
            AttackWall?.Invoke();
        }

        // PORTED_RVA: 0x4521154
        public override void Update(double deltaTime)
        {
            _seconds -= deltaTime;
            if (_seconds > 0.0)
            {
                return;
            }

            if (_building.IsBroken || _health.GetAmount() <= 0.0)
            {
                Complete();
                return;
            }

            Character.ClearDpadSpeed();
            DamageWall(_avatarViewDescription.WallDamage);

            if (_health.GetAmount() > 0.0)
            {
                int trapDamage = (int)_structureView.DamageTrap.Generate(_context.Player.Character, _arguments);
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
                        null,
                        _building.Description.Id);
                }
            }

            _seconds = WeaponDescription.AttackDamageTime + WeaponDescription.AttackEndingTime;
            if (_building.IsBroken || _health.GetAmount() <= 0.0)
            {
                Complete();
            }

            CallAttackWall();
        }

        // PORTED_RVA: 0x4521138
        private void CallAttackWall()
        {
            AttackWall?.Invoke();
        }

        // PORTED_RVA: 0x45218fc
        private void OnCancelled(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x4521720
        private void DamageWall(int amount)
        {
            if (!_building.CheckToDamage(Character, _context.LocationModel))
            {
                return;
            }

            bool isPlayer = Character == _context.Player.Character;
            _building.DamageBuilding(_context.Player, _context.LocationModel, amount, isPlayer, isPlayer ? string.Empty : "horde", string.Empty);
        }

        // PORTED_RVA: 0x4521944
        protected override void Completed()
        {
            base.Completed();
            if (_building.IsBroken)
            {
                Character.FinishCurrentAttack();
            }

            Character.States.Activate("default");
        }

        // PORTED_RVA: 0x4521ab8
        protected override void Disposed()
        {
            _cancelled.Changed -= OnCancelled;
        }
    }
}
