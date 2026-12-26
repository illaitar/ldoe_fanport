// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.CleanlinessLocationAction
using System;
using Assets.Core.Game.Dialogs.Cleanliness;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Resources;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class CleanlinessLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private const string UseCleanlinessAction = "use_cleanliness";
        private const string ResourceKey = "full_bottle";
        private readonly IActionDescription _useCleanlinessActionDescription;
        private readonly CharacterModel _character;
        private readonly BattleContext _context;
        private readonly ConsumableResource _cleanlinessResource;
        private bool _started;
        private double _elapsedTime;
        private ILocationObject _target;
        private IState _cancelled;
        private IState _auto;

        // PORTED_RVA: 0x453e804
        // PORTED_RVA: 0x453e8a0
        public event Action StartClean;

        // PORTED_RVA: 0x453e93c
        public CharacterModel Character => _character;

        // PORTED_RVA: 0x453e944
        public ILocationObject Target => _target;

        public float Duration
        {
            // PORTED_RVA: 0x453e94c
            get;
            // PORTED_RVA: 0x453e954
            private set;
        }

        // PORTED_RVA: 0x453e95c
        public bool Started => _started;

        // PORTED_RVA: 0x453e964
        public CleanlinessLocationAction(
            SimpleLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _target = target;
            _character = (CharacterModel)owner;
            _context = context;
            _useCleanlinessActionDescription = context.References.Actions[UseCleanlinessAction];
            _cleanlinessResource = _character.Stats.Get<ConsumableResource>("cleanliness");
            _cancelled = _character.States["cancel_action"];
            _auto = _character.States["auto"];
            Duration = 9f;
        }

        // PORTED_RVA: 0x453ecc8
        protected override void OnInit()
        {
            Vector3 direction = (_target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value - _character.Position).normalized;
            _started = false;
            _elapsedTime = 0.0;
            _character.SetRotation(direction.RotationVector());
            ConfirmCleanlinessDialog dialog = _context.ManagerModelView.DialogsModel.OverlayDialogs.Get<ConfirmCleanlinessDialog>("complete_cleanliness");
            dialog.Show();
            dialog.ConfirmButton.interactable = _useCleanlinessActionDescription.Check(_context.Player);
            dialog.SetAmount(_character, _useCleanlinessActionDescription, ResourceKey);
            dialog.AddOnConfirm(OnCleanlinessOkClick);
            dialog.ConfirmButton.gameObject.SetActive(_useCleanlinessActionDescription.Check(_context.Player));
            _cancelled.Changed += OnCancel;
            _auto.Changed += OnAutoChanged;
            _character.States.Deactivate("default");
            _character.States.Deactivate("player_stealth");
        }

        // PORTED_RVA: 0x453f3e0
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x453f3e4
        private void OnAutoChanged(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x453f42c
        private void OnCancel(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x453f474
        private void OnCleanlinessOkClick(bool result)
        {
            if (result && _useCleanlinessActionDescription.Check(_context.Player))
            {
                _useCleanlinessActionDescription.Make(_context.Player);
                StartCleanliness();
                return;
            }

            Complete();
        }

        // PORTED_RVA: 0x453f5ec
        private void StartCleanliness()
        {
            _character.States.Activate("busy");
            _cleanlinessResource.SetAmount(0.0);
            _started = true;
            StartClean?.Invoke();
        }

        // PORTED_RVA: 0x453f708
        public override void Update(double deltaTime)
        {
            if (!_started)
            {
                if (!_context.ManagerModelView.DialogsModel.OverlayDialogs.IsShow("complete_cleanliness"))
                {
                    Complete();
                }

                return;
            }

            _elapsedTime += deltaTime;
            _character.ClearDpadSpeed();
            if (_elapsedTime >= Duration)
            {
                Complete();
            }

            CallOnUpdate(deltaTime);
        }

        // PORTED_RVA: 0x453f830
        protected override void Completed()
        {
            base.Completed();
            _character.States.Activate("default");
            _character.States.Deactivate("busy");
            _cancelled.Changed -= OnCancel;
            _auto.Changed -= OnAutoChanged;
        }

        // PORTED_RVA: 0x453fb08
        protected override void Disposed()
        {
        }
    }
}
