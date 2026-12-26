// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.Descriptions.ActsAndBunkersDialogDescription
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.Descriptions;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.ActsDialog.Descriptions
{
    public class ActsAndBunkersDialogDescription : Description
    {
        // PORTED_RVA: 0x52e4f64
        public ActsDescription ActsDescription { get; }

        // PORTED_RVA: 0x52e4f6c
        public BunkersDescription BunkersDescription { get; }

        // PORTED_RVA: 0x52e4f74
        public RoadmapDescription RoadmapDescription { get; }

        // PORTED_RVA: 0x52e4f7c
        public ActsAndBunkersDialogDescription(IDictionary<string, object> descrNode)
            : base("acts_and_bunkers_dialog", descrNode)
        {
            IDictionary<string, object> actsNode = descrNode.TryGetNode("acts");
            ActsDescription = new ActsDescription(actsNode.GetString("id", ""), actsNode);
            IDictionary<string, object> bunkersNode = descrNode.TryGetNode("bunkers");
            BunkersDescription = new BunkersDescription(bunkersNode.GetString("id", ""), bunkersNode);
            IDictionary<string, object> roadmapNode = descrNode.TryGetNode("roadmap");
            RoadmapDescription = new RoadmapDescription("roadmap", roadmapNode);
        }
    }
}
