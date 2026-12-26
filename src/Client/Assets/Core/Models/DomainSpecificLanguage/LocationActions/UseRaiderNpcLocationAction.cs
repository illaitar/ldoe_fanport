// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.UseRaiderNpcLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.OverlayDialogs.Raids.Quests;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Property;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class UseRaiderNpcLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private readonly CharacterModel _character;
        private readonly BattleContext _context;
        private readonly ILocationObject _target;
        private readonly IState _cancelled;
        private readonly IState _auto;
        private bool _overlayShown;

        // PORTED_RVA: 0x45c7db0
        public UseRaiderNpcLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _target = target;
            _context = context;
            _character = (CharacterModel)owner;
            _cancelled = _character.States["cancel_action"];
            _auto = _character.States["auto"];
        }

        // PORTED_RVA: 0x45c7fec
        protected override void OnInit()
        {
            Vector3 direction = _target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value - _character.Position;
            _character.SetRotation(direction.normalized.RotationVector());
            _character.States.Deactivate("player_stealth");
            _character.States.Activate("busy");
            _character.States.Deactivate("default");
            IDictionary<string, object> data = _context.References.ContentViews["raider_npc"].ParamsNode;
            string eventReqId = data.GetString("event_dialog_requirement_id", string.Empty);
            IRequirement eventRequirement = _context.References.Requirements[eventReqId].Requirement;
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddEntity("character", _character);
            arguments.AddEntity("location", _context.LocationModel);
            if (eventRequirement.Check(_context.Player, arguments))
            {
                RaidersEventQuestsDialog dialog = _context.ManagerModelView.DialogsModel.OverlayDialogs.Get<RaidersEventQuestsDialog>("raiders_event_quests");
                dialog.AddOnConfirm(OnConfirmClick);
                dialog.Show();
                _overlayShown = true;
            }
            else
            {
                string repReqId = data.GetString("reputation_dialog_requirement_id", string.Empty);
                IRequirement repRequirement = _context.References.Requirements[repReqId].Requirement;
                if (repRequirement.Check(_context.Player, arguments))
                {
                    Dictionary<string, object> param = new Dictionary<string, object>
                    {
                        { "character", _character },
                        { "location", _context.LocationModel },
                        { "inventories", _context.Player.PlayerInventories.Get("raider_reputation") }
                    };
                    _context.ManagerModelView.DialogsModel.ShowDialogAsync(new DialogParams("raiders_share", param));
                    _context.ManagerModelView.DialogsModel.AddActionOnHiddenCurrentDialog(OnHideDialog);
                }
            }
            _cancelled.Changed += OnCancel;
            _auto.Changed += OnAutoChanged;
        }

        // PORTED_RVA: 0x45c8b98
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x45c8b9c
        private void OnHideDialog(string dialogId)
        {
            _context.ManagerModelView.DialogsModel.RemoveActionOnHiddenCurrentDialog(OnHideDialog);
            Completed();
        }

        // PORTED_RVA: 0x45c8c48
        private void OnConfirmClick(bool result)
        {
            Complete();
        }

        // PORTED_RVA: 0x45c8c90
        private void OnAutoChanged(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x45c8cd8
        private void OnCancel(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x45c8d20
        public override void Update(double deltaTime)
        {
            if (_overlayShown && !_context.ManagerModelView.DialogsModel.OverlayDialogs.IsShow("raiders_event_quests"))
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x45c8dc4
        protected override void Completed()
        {
            base.Completed();
            _character.States.Activate("default");
            _character.States.Deactivate("busy");
            _cancelled.Changed -= OnCancel;
            _auto.Changed -= OnAutoChanged;
            _context.ManagerModelView.DialogsModel.OverlayDialogs.Hide("raiders_event_quests");
        }

        // PORTED_RVA: 0x45c90dc
        protected override void Disposed()
        {
        }
    }
}
