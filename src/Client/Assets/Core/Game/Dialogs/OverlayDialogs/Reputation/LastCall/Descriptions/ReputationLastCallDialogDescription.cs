// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.LastCall.Descriptions.ReputationLastCallDialogDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.LastCall.Descriptions
{
    public sealed class ReputationLastCallDialogDescription
    {
        // PORTED_RVA: 0x4f6b65c
        public ReputationEventFinishedStepDescription EventFinishedStep { get; }

        // PORTED_RVA: 0x4f6b664
        public ReputationLastCallStepDescription LastCallStep { get; }

        // PORTED_RVA: 0x4f656d0
        public ReputationLastCallDialogDescription(IDictionary<string, object> descrNode)
        {
            EventFinishedStep = new ReputationEventFinishedStepDescription(descrNode.GetNode("event_finished_step"));
            LastCallStep = new ReputationLastCallStepDescription(descrNode.GetNode("last_call_step"));
        }
    }
}
