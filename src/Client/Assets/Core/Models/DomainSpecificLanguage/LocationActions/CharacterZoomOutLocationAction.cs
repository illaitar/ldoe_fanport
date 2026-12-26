// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.CharacterZoomOutLocationAction
using System;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.PlayerPerks;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class CharacterZoomOutLocationAction : LocationActionBase<CharacterZoomOutLocationActionDescription>
    {
        private double _timer;
        private IState _disableActionsState;
        private readonly IPlayerPerkSlot _playerPerkSlotLeft;
        private readonly IPlayerPerkSlot _playerPerkSlotRight;
        private readonly IState _cancelled;
        private readonly IState _zoomOutState;

        // PORTED_RVA: 0x4539af8
        // PORTED_RVA: 0x4539b94
        public event Action OnStop;

        public bool ExitSequence
        {
            // PORTED_RVA: 0x4539c30
            get;
            // PORTED_RVA: 0x4539c38
            private set;
        }

        public CharacterModel Character
        {
            // PORTED_RVA: 0x4539c40
            get;
            // PORTED_RVA: 0x4539c48
            private set;
        }

        // PORTED_RVA: 0x4539c50
        public CharacterZoomOutLocationAction(
            CharacterZoomOutLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            Character = (CharacterModel)owner;
            _playerPerkSlotLeft = context.Player.PerkSlots["left"];
            _playerPerkSlotRight = context.Player.PerkSlots["right"];
            _cancelled = Character.States["cancel_action"];
            _disableActionsState = Character.States["disable_actions"];
            _zoomOutState = Character.States["zoom_out"];
        }

        // PORTED_RVA: 0x4539f78
        private void OnPerkSet(IPlayerPerkSlot playerPerkSlot, string s)
        {
            StartExitSequence();
        }

        // PORTED_RVA: 0x4539ff8
        protected override void OnInit()
        {
            _disableActionsState.Changed += OnStateChanged;
            _playerPerkSlotLeft.Set += OnPerkSet;
            _playerPerkSlotRight.Set += OnPerkSet;
            _cancelled.Changed += OnCancelled;
            _zoomOutState.Activate(Character);
        }

        // PORTED_RVA: 0x453a33c
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x453a340
        private void OnCancelled(IState state)
        {
            StartExitSequence();
        }

        // PORTED_RVA: 0x453a344
        private void OnStateChanged(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x453a38c
        public float GetProgress()
        {
            return (float)(_timer / Description.Delay);
        }

        // PORTED_RVA: 0x453a3e0
        public override void Update(double deltaTime)
        {
            _timer += deltaTime;
            CallOnUpdate(deltaTime);
            if (ExitSequence && _timer >= Description.Delay + Description.Delay)
            {
                Complete();
                return;
            }

            if (_timer >= Description.Delay && !ExitSequence)
            {
                StartExitSequence();
            }
        }

        // PORTED_RVA: 0x4539f7c
        private void StartExitSequence()
        {
            if (!ExitSequence)
            {
                ExitSequence = true;
                _timer = Description.Delay;
                OnStop?.Invoke();
            }
        }

        // PORTED_RVA: 0x453a4d0
        protected override void Completed()
        {
            _zoomOutState.Deactivate(Character);
        }

        // PORTED_RVA: 0x453a57c
        protected override void Disposed()
        {
            _disableActionsState.Changed -= OnStateChanged;
            _playerPerkSlotLeft.Set -= OnPerkSet;
            _playerPerkSlotRight.Set -= OnPerkSet;
            _cancelled.Changed -= OnCancelled;
        }
    }
}
