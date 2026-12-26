// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ExtractorStartLocationAction
using System.Collections.Generic;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.State;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Extensions;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ExtractorStartLocationAction : LocationActionBase<ExtractorStartLocationActionDescription>
    {
        private readonly BattleContext _context;
        private readonly IState _cancelled;
        private readonly IState _auto;
        private readonly IActionDescription _action;
        private bool _payedByAds;
        private bool _needsPayment;
        private const string ExtractingStateComponentKey = "extracting_state";
        private const string ExtractingDifficultyComponentKey = "extracting_difficulty";
        private const string WorkTimeComponentKey = "work_time";
        private const string StartCountComponentKey = "start_count";

        public CharacterModel Character
        {
            // PORTED_RVA: 0x455815c
            get;
        }

        public ILocationObject Target
        {
            // PORTED_RVA: 0x4558164
            get;
        }

        public bool Result
        {
            // PORTED_RVA: 0x455816c
            get;
            // PORTED_RVA: 0x4558174
            private set;
        }

        // PORTED_RVA: 0x455817c
        public ExtractorStartLocationAction(ExtractorStartLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            Target = target;
            _context = context;
            Character = (CharacterModel)owner;
            _cancelled = Character.States["cancel_action"];
            _auto = Character.States["auto"];
            _action = _context.References.Actions[Description.ActionId];
        }

        // PORTED_RVA: 0x4558418
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x455841c
        protected override void OnStart()
        {
            Vector3 direction = (Target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value - Character.Position).normalized;
            Character.SetRotation(direction.RotationVector(), true);
            LocationObjectModel targetObj = (LocationObjectModel)Target;
            int startCount = targetObj.Description.Components.Get<LocationIntObjectComponentDescription>(StartCountComponentKey).GetAmount(_context.LocationsManager.Current, targetObj);
            _needsPayment = startCount < 1;
            ModalDialogController dialog;
            if (_needsPayment)
            {
                ActionStacksPayDialogController payDialog = _context.ManagerModelView.DialogsModel.OverlayDialogs.Get<ActionStacksPayDialogController>("action_stacks_pay");
                if (payDialog.IsShow || payDialog.IsAnimate)
                {
                    Complete();
                    return;
                }
                payDialog.Setup(Character, _action, Description.ContentViewId);
                _payedByAds = false;
                payDialog.AddOnConfirm(result =>
                {
                    _payedByAds = result && payDialog.IsConfirmedByAds;
                    Result = result;
                    Complete();
                });
                dialog = payDialog;
            }
            else
            {
                YesNoDialog yesNoDialog = _context.ManagerModelView.DialogsModel.OverlayDialogs.Get<YesNoDialog>("yes_no");
                if (yesNoDialog.IsShow || yesNoDialog.IsAnimate)
                {
                    Complete();
                    return;
                }
                yesNoDialog.Setup(Description.ContentViewId);
                yesNoDialog.AddOnConfirm(OnConfirmClick);
                dialog = yesNoDialog;
            }
            dialog.Show();
            _cancelled.Changed += OnCancel;
            _auto.Changed += OnAutoChanged;
            Character.States.Deactivate("player_stealth");
            Character.States.Activate("busy");
            Character.States.Deactivate("default");
        }

        // PORTED_RVA: 0x4558cd8
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4558cdc
        private void OnConfirmClick(bool result)
        {
            Result = result;
            Complete();
        }

        // PORTED_RVA: 0x4558d38
        private void MakeAction(bool result)
        {
            if (!result)
            {
                return;
            }
            if (_needsPayment)
            {
                Arguments.Arguments arguments = new Arguments.Arguments();
                arguments.AddEntity("player", _context.Player);
                arguments.AddEntity("location", _context.LocationModel);
                arguments.AddObject("location_object", Target);
                if (_payedByAds)
                {
                    _action.Reward.Award(_context.Player, arguments);
                }
                else
                {
                    if (!_action.Check(_context.Player, arguments))
                    {
                        return;
                    }
                    _action.Make(_context.Player, arguments);
                }
                ActionStacksPayLocationActionAnalyticsHelper.TrySendConfiguredAnalytics(Description, _context, Target, _action.Price);
                LocationObjectModel targetObj = (LocationObjectModel)Target;
                LocationIntObjectComponentDescription startCountDesc = targetObj.Description.Components.Get<LocationIntObjectComponentDescription>(StartCountComponentKey);
                int amount = startCountDesc.GetAmount(_context.LocationsManager.Current, targetObj);
                startCountDesc.SetAmount(_context.LocationsManager.Current, targetObj, amount + 1);
            }
            StartExtractor();
        }

        // PORTED_RVA: 0x4559264
        private void StartExtractor()
        {
            LocationObjectModel targetObj = (LocationObjectModel)Target;
            LocationModel location = _context.LocationsManager.Current;
            ProducerManager producerManager = _context.Player.Context.ProducerManager;
            ProducerScope scope = _context.Player.Context.ProducerScopes.ForLocation(location);
            Dictionary<string, object> overrides = new Dictionary<string, object>
            {
                ["extractor_difficulty"] = Description.ExtractorDifficulty
            };
            producerManager.StartUnique(Description.ProducerId, scope, new ProducerStartArgs(overrides));
            targetObj.Description.Components.Get<LocationSbyteObjectComponentDescription>(ExtractingStateComponentKey).SetAmount(location, targetObj, 1);
            targetObj.Description.Components.Get<LocationSbyteObjectComponentDescription>(ExtractingDifficultyComponentKey).SetAmount(location, targetObj, (sbyte)Description.ExtractorDifficulty);
            targetObj.Description.Components.Get<LocationIntObjectComponentDescription>(WorkTimeComponentKey).SetAmount(location, targetObj, Description.WorkTime);
        }

        // PORTED_RVA: 0x455957c
        private void OnAutoChanged(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x45595c4
        private void OnCancel(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x455960c
        protected override void Completed()
        {
            MakeAction(Result);
            base.Completed();
            Character.States.Activate("default");
            Character.States.Deactivate("busy");
            _cancelled.Changed -= OnCancel;
            _auto.Changed -= OnAutoChanged;
            _context.ManagerModelView.DialogsModel.OverlayDialogs.Hide(_needsPayment ? "action_stacks_pay" : "yes_no");
        }

        // PORTED_RVA: 0x455996c
        protected override void Disposed()
        {
        }
    }
}
