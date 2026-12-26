// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.DelayLocationAction`1
using System;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class DelayLocationAction<TDescription> : LocationActionBase<TDescription>, IDelayLocationLocationAction, ICharacterAndTargetLocationAction, ICharacterLocationAction, ILocationAction, ISerializableObject, ITargetLocationAction where TDescription : DelayLocationActionDescription
    {
        protected readonly BattleContext _context;
        protected readonly ILocationObject _target;
        protected readonly CharacterModel _character;
        private readonly bool _stopMove;
        private readonly float _delay;
        private readonly float _duration;
        private double _timer;
        private bool _delayCompleted;

        // PORTED_RVA: 0x82c48b4
        public event Action DelayComplete;

        public ILocationObject Target
        {
            // PORTED_RVA: 0x82c49ec
            get => _target;
        }

        public CharacterModel Character
        {
            // PORTED_RVA: 0x82c49f4
            get => _character;
        }

        public bool IsCancelled
        {
            // PORTED_RVA: 0x82c49fc
            get => CurrentStatus == LocationActionStatus.Complete && _timer < _delay;
        }

        public double Progress
        {
            // PORTED_RVA: 0x82c4a34
            get;
            // PORTED_RVA: 0x82c4a3c
            private set;
        }

        // PORTED_RVA: 0x82c4a44
        public DelayLocationAction(TDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _target = target;
            _character = (CharacterModel)owner;
            _stopMove = Description.StopMove;
            _delay = Description.Delay;
            _duration = Description.Delay + Description.Duration;
        }

        // PORTED_RVA: 0x82c4b4c
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x82c4b50
        protected override void OnStart()
        {
            if (!Description.IsSimple)
            {
                _character.States.Deactivate("default");
                if (!Description.Interrupted)
                {
                    _character.States.Activate("busy");
                }
            }

            if (_delay <= 0f)
            {
                CallDelayComplete();
                if (_duration <= 0f)
                {
                    Complete();
                }
            }
        }

        // PORTED_RVA: 0x82c4d40
        public override void Update(double deltaTime)
        {
            if (_stopMove)
            {
                _character.ClearDpadSpeed();
            }

            _timer += deltaTime;
            if (_timer >= _delay)
            {
                Progress = (_timer - _delay) / Description.Duration;
                if (!_delayCompleted)
                {
                    CallDelayComplete();
                }

                if (_timer >= _duration)
                {
                    Complete();
                }
            }
        }

        // PORTED_RVA: 0x82c4e2c
        private void CallDelayComplete()
        {
            _delayCompleted = true;
            OnDelayComplete();
            DelayComplete?.Invoke();
        }

        // PORTED_RVA: 0x82c4e70
        protected virtual void OnDelayComplete()
        {
        }

        // PORTED_RVA: 0x82c4e74
        protected override void Completed()
        {
            base.Completed();
            if (!Description.IsSimple)
            {
                _character.States.Activate("default");
                if (!Description.Interrupted)
                {
                    _character.States.Deactivate("busy");
                }
            }
        }

        // PORTED_RVA: 0x82c5018
        protected override void Disposed()
        {
        }
    }
}
