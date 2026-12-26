// PORTED_CLASS: LocalPackages.Producer.Tasks.DialogTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Factory;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class DialogTask : ProducerTask<DialogTaskDescription>
    {
        private DialogModelView _dialogModelView;
        private bool _dialogClosed;
        private string _targetDialogId;
        private string _actionId;

        // PORTED_RVA: 0x4794248
        public DialogTask(DialogTaskDescription description, IProducerContext context) : base(description, context)
        {
        }

        // PORTED_RVA: 0x47942a8
        protected override void OnStart()
        {
            _dialogClosed = false;
            _targetDialogId = Values.Read("dialog_id", Description.DialogId);
            _actionId = Values.Read("action_id", Description.ActionId);
            _dialogModelView = Context.EntityContext?.ModelView?.DialogsModel;
            if (_dialogModelView == null)
            {
                _dialogClosed = true;
            }
            else
            {
                _dialogModelView.DialogHide += OnDialogHide;
                if (!string.IsNullOrEmpty(_actionId))
                {
                    RunLocationAction();
                }
                else
                {
                    _dialogClosed = true;
                }
            }

            _ = LogsTrace;
        }

        // PORTED_RVA: 0x47949d0
        protected override void OnUpdate()
        {
        }

        // PORTED_RVA: 0x47949d4
        protected override bool CanComplete()
        {
            return _dialogClosed;
        }

        // PORTED_RVA: 0x47949dc
        protected override void OnStop()
        {
            UnsubscribeFromDialogHide();
        }

        // PORTED_RVA: 0x4794a90
        protected override void OnComplete()
        {
            UnsubscribeFromDialogHide();
        }

        // PORTED_RVA: 0x4794a94
        protected override void OnReset()
        {
            UnsubscribeFromDialogHide();
            _dialogClosed = false;
            _targetDialogId = null;
            _actionId = null;
        }

        // PORTED_RVA: 0x47949e0
        private void UnsubscribeFromDialogHide()
        {
            if (_dialogModelView != null)
            {
                _dialogModelView.DialogHide -= OnDialogHide;
                _dialogModelView = null;
            }
        }

        // PORTED_RVA: 0x4794ac8
        private void OnDialogHide(string dialogId)
        {
            if (!string.IsNullOrEmpty(_targetDialogId) && dialogId != _targetDialogId)
            {
                return;
            }

            _dialogClosed = true;
        }

        // PORTED_RVA: 0x47945a0
        private void RunLocationAction()
        {
            LocationModel location = Context.Location;
            LocationActionDescriptionBase actionDescription = Context.EntityContext?.References?.LocationActions?.Get<LocationActionDescriptionBase>(_actionId);
            if (location == null || actionDescription == null)
            {
                _dialogClosed = true;
                return;
            }

            var playerAvatar = Context.EntityContext?.Player?.Character;
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(
                actionDescription.Type,
                new object[] { actionDescription, location.BattleContext, playerAvatar, null });
            location.Actions.AddAction(action);
        }
    }
}
