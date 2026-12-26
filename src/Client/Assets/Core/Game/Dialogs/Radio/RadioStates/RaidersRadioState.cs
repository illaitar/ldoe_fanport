// PORTED_CLASS: Assets.Core.Game.Dialogs.Radio.RadioStates.RaidersRadioState
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;

namespace Assets.Core.Game.Dialogs.Radio.RadioStates
{
    public class RaidersRadioState : RadioState
    {
        private IRequirement _dilogRequirement;
        private RaidersStateViewDescription _stateViewDescription;

        // PORTED_RVA: 0x4ed5e58
        public override void Init(string key, GameManager manager, Arguments arguments, RadioStateViewDescription viewDescription, RadioDialogContainer container)
        {
            base.Init(key, manager, arguments, viewDescription, container);
            _stateViewDescription = new RaidersStateViewDescription(_manager.References.ContentViews["raiders_state_view"].ParamsNode);
            _dilogRequirement = _manager.References.Requirements[_stateViewDescription.RequirementId].Requirement;
        }

        // PORTED_RVA: 0x4ed6164
        public override void Set()
        {
            base.Set();
            UpdateMarker(true);
            PlaySound();
        }

        // PORTED_RVA: 0x4ed6188
        protected override void OnConfirmClick()
        {
            YesNoDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<YesNoDialog>("yes_no");
            if (dialog.IsShow)
            {
                return;
            }

            if (_dilogRequirement.Check(_manager.Player, _arguments))
            {
                dialog.Setup(_stateViewDescription.YesNoCaptionText, _stateViewDescription.YesNoDescriptionText, _stateViewDescription.YesNoConfirmText);
                dialog.AddOnConfirm(OnOkClick);
                dialog.Show();
            }
            else
            {
                QuestActivate();
            }
        }

        // PORTED_RVA: 0x4ed64f0
        private void OnOkClick(bool result)
        {
            if (result)
            {
                QuestActivate();
            }
        }

        // PORTED_RVA: 0x4ed635c
        private void QuestActivate()
        {
            if (_action.Check(_manager.Player, _arguments))
            {
                _action.Make(_manager.Player, _arguments);
                RefreshConfirmButtonState();
                _radioDialogContainer.RadioDialogMessages.ShowNext(_manager);
                Refresh();
            }
        }

        // PORTED_RVA: 0x4ece5c0
        public RaidersRadioState()
        {
        }
    }
}
