// PORTED_CLASS: Assets.Core.Game.Battle.BehaviourNodeUIStateCondition
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Companions;
using Assets.Core.Models.Description;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Battle
{
    public class BehaviourNodeUIStateCondition : TypedDescription, IBehaviourConditionDescription
    {
        public string Target;
        public UIViewState State;
        public string Mode;

        // PORTED_RVA: 0x4a4845c
        public BehaviourNodeUIStateCondition(IDictionary<string, object> descrNode)
            : base(descrNode.GetString("id", ""), descrNode)
        {
            Target = descrNode.GetString("target", "");
            State = descrNode.GetString("state", "") == "Open" ? UIViewState.Open : UIViewState.Close;
            Mode = descrNode.GetString("mode", "");
        }

        // PORTED_RVA: 0x4a485b4
        public bool Check(Player player)
        {
            bool isOpen = GetTargetOpenState(player);
            return State == UIViewState.Open ? isOpen : !isOpen;
        }

        // PORTED_RVA: 0x4a485dc
        private bool GetTargetOpenState(Player player)
        {
            bool isOpen = player.Context.ModelView.DialogsModel.IsDialogOpen(Target);
            if (string.IsNullOrEmpty(Mode))
            {
                return isOpen;
            }

            if (!isOpen)
            {
                return false;
            }

            if (Target == "companion" && Mode == "upgrade")
            {
                if (player.Context.ModelView.ModalDialogsManager.OverlayDialogs.TryGetDialog(out CompanionDialogModel companionDialogModel) &&
                    companionDialogModel.IsShow.Value)
                {
                    return companionDialogModel.IsUpgrading;
                }
            }

            return false;
        }
    }
}
