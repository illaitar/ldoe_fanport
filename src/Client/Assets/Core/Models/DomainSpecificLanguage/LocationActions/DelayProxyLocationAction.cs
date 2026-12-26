// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.DelayProxyLocationAction
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class DelayProxyLocationAction : ProxyLocationActionBase<DelayProxyLocationActionDescription>, ICharacterAndTargetLocationAction, ICharacterLocationAction, ILocationAction, ISerializableObject, ITargetLocationAction
    {
        private readonly IList<IState> _interruptionStates = new List<IState>();
        private double _elapsedTime;

        public CharacterModel Character
        {
            // PORTED_RVA: 0x454acf0
            get;
        }

        public ILocationObject Target
        {
            // PORTED_RVA: 0x454acf8
            get => _target;
        }

        // PORTED_RVA: 0x454ad00
        public DelayProxyLocationAction(DelayProxyLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            Character = (CharacterModel)_owner;
        }

        // PORTED_RVA: 0x454ae20
        protected override void OnInit()
        {
            foreach (string stateId in Description.InterruptionStates)
            {
                IState state = Character.States[stateId];
                state.Changed += OnStateChanged;
                _interruptionStates.Add(state);
            }

            if (Description.InterruptOnCharacterDeath)
            {
                Character.Died += OnCharacterDied;
            }
        }

        // PORTED_RVA: 0x454b1c0
        protected override void OnStart()
        {
            if (!Description.IsSimple)
            {
                Character.States.Activate("busy");
                Character.States.Deactivate("default");
            }
        }

        // PORTED_RVA: 0x454b344
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            if (_elapsedTime < Description.Delay)
            {
                return;
            }

            DoAction();
            Complete();
        }

        // PORTED_RVA: 0x454b3f8
        protected virtual void OnStateChanged(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x454b440
        private void OnCharacterDied(CharacterModel character)
        {
            Complete();
        }

        // PORTED_RVA: 0x454b488
        protected override void Completed()
        {
            base.Completed();
            if (!Description.IsSimple)
            {
                Character.States.Deactivate("busy");
                Character.States.Activate("default");
            }
        }

        // PORTED_RVA: 0x454b62c
        protected override void Disposed()
        {
            foreach (IState state in _interruptionStates)
            {
                state.Changed -= OnStateChanged;
            }

            if (Description.InterruptOnCharacterDeath)
            {
                Character.Died -= OnCharacterDied;
            }

            _interruptionStates.Clear();
        }
    }
}
