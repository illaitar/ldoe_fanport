// PORTED_CLASS: Assets.Core.Game.Battle.BehaviourNodeRadioSignalCondition
using System.Collections.Generic;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Dialogs.Radio;
using Assets.Core.Models.Description;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Battle
{
    public class BehaviourNodeRadioSignalCondition : TypedDescription, IBehaviourConditionDescription
    {
        public string SignalId;
        public bool RequireInteractionButton;

        // PORTED_RVA: 0x4a47e50
        public BehaviourNodeRadioSignalCondition(IDictionary<string, object> descrNode)
            : base(descrNode.GetString("id", ""), descrNode)
        {
            SignalId = descrNode.GetString("signal_id", "");
            RequireInteractionButton = descrNode.GetBool("require_interaction_button", true);
        }

        // PORTED_RVA: 0x4a47f48
        public bool Check(Player player)
        {
            if (!BehaviourNodeDialogHelper.TryGetCurrentDialog(player, "radio", out DialogController dialog))
            {
                return false;
            }

            if (dialog is RadioDialog radioDialog &&
                (string.IsNullOrEmpty(SignalId) || radioDialog.CurrentSignalId == SignalId))
            {
                return !RequireInteractionButton || radioDialog.IsInteractionButtonActive;
            }

            return false;
        }
    }
}
