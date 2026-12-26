// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.RepairFurnitureLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class RepairFurnitureLocationAction : LocationActionBase<DurationLocationActionDescription>
    {
        private readonly CharacterModel _character;
        private readonly IBuilding _building;
        private readonly IState _cancelled;
        private double _elapsedTime;

        public CharacterModel Character
        {
            // PORTED_RVA: 0x4595c8c
            get => _character;
        }

        public IBuilding Building
        {
            // PORTED_RVA: 0x4595c94
            get => _building;
        }

        // PORTED_RVA: 0x4595c9c
        public RepairFurnitureLocationAction(
            DurationLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _building = (IBuilding)target;
            _character = (CharacterModel)owner;
            _cancelled = _character.States["cancel_action"];
        }

        // PORTED_RVA: 0x4595e98
        protected override void OnInit()
        {
            Vector3 direction = (_building.GetProperty<IPrimitiveProperty<Vector3>>("position").Value - _character.Position).normalized;
            _character.SetRotation(direction.RotationVector(), true);
            _character.ClearDpadSpeed();
            _cancelled.Changed += OnCancelled;
            _elapsedTime = 0d;
            _character.States.Deactivate("player_stealth");
        }

        // PORTED_RVA: 0x459626c
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x4596270
        private void OnCancelled(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x45962b8
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            if (_elapsedTime >= Description.Duration)
            {
                _building.Repair();
                Complete();
            }
        }

        // PORTED_RVA: 0x45963c8
        protected override void Completed()
        {
            _character.States.Activate("default");
            base.Completed();
        }

        // PORTED_RVA: 0x45964b8
        protected override void Disposed()
        {
            _cancelled.Changed -= OnCancelled;
        }
    }
}
