// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.UseHideoutLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class UseHideoutLocationAction : SimpleCharacterLocationActionBase<UseHideoutLocationActionDescription>
    {
        private bool _entering;
        private bool _waiting;
        private bool _exiting;
        private double _elapsedTime;
        private readonly BattleContext _context;
        private readonly CharacterModel _character;
        private IState _inHideout;

        // PORTED_RVA: 0x45c5118
        // PORTED_RVA: 0x45c51b4
        public event Action OnEnter;

        // PORTED_RVA: 0x45c5250
        // PORTED_RVA: 0x45c52ec
        public event Action OnWait;

        // PORTED_RVA: 0x45c5388
        // PORTED_RVA: 0x45c5424
        public event Action OnExit;

        public float CurrentTime
        {
            // PORTED_RVA: 0x45c54c0
            get;
            // PORTED_RVA: 0x45c54c8
            private set;
        }

        // PORTED_RVA: 0x45c54d0
        public UseHideoutLocationAction(UseHideoutLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _character = (CharacterModel)owner;
            _context = context;
        }

        // PORTED_RVA: 0x45c55ac
        protected override void OnInit()
        {
            base.OnInit();
            _inHideout = _character.States["in_hideout"];
            _inHideout.Changed += OnInHideoutStateChanged;
        }

        // PORTED_RVA: 0x45c576c
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x45c5770
        private void OnInHideoutStateChanged(IState state)
        {
            if (!state.Activated)
            {
                _elapsedTime = Description.ExitTime;
            }
        }

        // PORTED_RVA: 0x45c5838
        public override void Update(double deltaTime)
        {
            CallOnUpdate(deltaTime);
            if (Description.AutoExit && _waiting)
            {
                _elapsedTime += deltaTime;
            }
            if (_elapsedTime >= Description.EndTime)
            {
                IActionDescription useAction = _context.References.Actions[Description.UseAction];
                if (useAction.Check(_character))
                {
                    useAction.Make(_character);
                }
                Complete();
                return;
            }
            if (_elapsedTime >= Description.ExitTime)
            {
                if (!_exiting)
                {
                    _exiting = true;
                    OnExit?.Invoke();
                }
                CurrentTime = (float)((_elapsedTime - Description.ExitTime) / (Description.EndTime - Description.ExitTime));
                return;
            }
            if (_elapsedTime >= Description.WaitTime)
            {
                if (!_waiting)
                {
                    _waiting = true;
                    if (Description.AutoExit)
                    {
                        _inHideout.Activate(_character);
                    }
                    OnWait?.Invoke();
                }
                return;
            }
            if (_elapsedTime >= Description.EnterTime)
            {
                if (!_entering)
                {
                    _entering = true;
                    OnEnter?.Invoke();
                }
                CurrentTime = (float)(_elapsedTime / Description.WaitTime);
            }
        }

        // PORTED_RVA: 0x45c5ba4
        protected override void Disposed()
        {
            if (_inHideout != null)
            {
                _inHideout.Changed -= OnInHideoutStateChanged;
            }
            base.Disposed();
        }
    }
}
