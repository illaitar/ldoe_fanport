// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.DisassembleBuildingLocationAction
using System;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Property;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class DisassembleBuildingLocationAction : LocationActionBase<DurationLocationActionDescription>
    {
        private readonly BattleContext _context;
        private readonly CharacterModel _character;
        private readonly IBuilding _building;
        private double _waitTime;
        private bool _disassembled;
        private IState _cancelState;

        // PORTED_RVA: 0x454e5a8
        // PORTED_RVA: 0x454e644
        public event Action OnDisassemble;

        // PORTED_RVA: 0x454e6e0
        // PORTED_RVA: 0x454e790
        public event Action<IRewardResult> OnDisassembled;

        public IBuilding Building
        {
            // PORTED_RVA: 0x454e840
            get => _building;
        }

        public CharacterModel Character
        {
            // PORTED_RVA: 0x454e848
            get => _character;
        }

        // PORTED_RVA: 0x454e850
        public DisassembleBuildingLocationAction(DurationLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _character = (CharacterModel)owner;
            _building = (IBuilding)target;
        }

        // PORTED_RVA: 0x454e994
        protected override void OnInit()
        {
            _character.ClearDpadSpeed();
            Vector3 direction = (_building.GetProperty<IPrimitiveProperty<Vector3>>("position").Value - _character.Position).normalized;
            _character.SetRotation(direction.RotationVector(), true);
            _character.States.Deactivate("default");
            _cancelState = _character.States["cancel_action"];
            _cancelState.Changed += OnCancelChanged;
            _character.States.Deactivate("player_stealth");
        }

        // PORTED_RVA: 0x454ee90
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x454ee94
        private void OnCancelChanged(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x454eedc
        public override void Update(double deltaTime)
        {
            UpdateDisassemble(deltaTime);
        }

        // PORTED_RVA: 0x454eee0
        private void UpdateDisassemble(double deltaTime)
        {
            _waitTime += deltaTime;
            if (_waitTime < Description.Duration)
            {
                return;
            }
            if (!_disassembled)
            {
                OnDisassemble?.Invoke();
                Arguments.Arguments arguments = new Arguments.Arguments();
                arguments.AddEntity("building", _building);
                arguments.AddEntity("character", _character);
                IRewardResult result = _building.Description.RemoveReward.Award(_context.Player, arguments);
                OnDisassembled?.Invoke(result);
                _disassembled = true;
            }
            Complete();
        }

        // PORTED_RVA: 0x454f1c0
        protected override void Completed()
        {
            _character.States.Activate("default");
            _cancelState.Changed -= OnCancelChanged;
            base.Completed();
        }

        // PORTED_RVA: 0x454f370
        protected override void Disposed()
        {
        }
    }
}
