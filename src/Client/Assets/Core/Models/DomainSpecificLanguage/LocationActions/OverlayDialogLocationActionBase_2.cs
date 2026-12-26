// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.OverlayDialogLocationActionBase`2
using Assets.Core.Game.Dialogs;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public abstract class OverlayDialogLocationActionBase<T, T2> : LocationActionBase<T>
        where T : OverlayDialogLocationActionDescription
        where T2 : ModalDialogController
    {
        protected T2 Dialog;
        protected BattleContext Context;
        protected readonly CharacterModel Character;
        private readonly IState _auto;
        private readonly IState _cancelled;
        private readonly ILocationObject _target;

        // PORTED_RVA: 0x76e9324
        public OverlayDialogLocationActionBase(T description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _target = target;
            Context = context;
            Character = (CharacterModel)owner;
            _cancelled = Character.States["cancel_action"];
            _auto = Character.States["auto"];
        }

        // PORTED_RVA: 0x76e9558
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x76e955c
        protected override void OnStart()
        {
            if (_target != null)
            {
                RotateCharacterToTarget(_target, Character);
            }

            if (Dialog.IsShow || Dialog.IsAnimate)
            {
                Complete();
                return;
            }

            SetupDialog();
            Dialog.DialogHidden += OnDialogHidden;
            Dialog.Show();
            _cancelled.Changed += OnCancel;
            _auto.Changed += OnAutoChanged;
            Character.States.Deactivate("player_stealth");
        }

        // PORTED_RVA: 0x76e9830
        private void RotateCharacterToTarget(ILocationObject target, CharacterModel character)
        {
            Vector3 direction = (target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value - character.Position).normalized;
            character.SetRotation(direction.RotationVector());
        }

        // PORTED_RVA: 0x76e9a94
        private void OnDialogHidden()
        {
            Complete();
        }

        protected abstract void SetupDialog();

        // PORTED_RVA: 0x76e9ab0
        private void OnAutoChanged(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x76e9acc
        private void OnCancel(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x76e9ae8
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x76e9aec
        protected override void Disposed()
        {
            _cancelled.Changed -= OnCancel;
            _auto.Changed -= OnAutoChanged;
            Dialog.DialogHidden -= OnDialogHidden;
            if (Dialog.IsShow)
            {
                Dialog.Hide();
            }
        }
    }
}
