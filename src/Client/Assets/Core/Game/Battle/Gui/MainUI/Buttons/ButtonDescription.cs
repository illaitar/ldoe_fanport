// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonDescription
using System.Collections.Generic;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class ButtonDescription : Description
    {
        // PORTED_RVA: 0x4d055b0
        public List<EnableStatusDescription> StatusDescriptions { get; }

        // PORTED_RVA: 0x4d055b8
        public List<EnableStatusDescription> VisibleStatusDescriptions { get; }

        // PORTED_RVA: 0x4d055c0
        public ButtonDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            StatusDescriptions = new List<EnableStatusDescription>();
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("status_checkers"))
            {
                StatusDescriptions.Add(BuildTypedDescription<EnableStatusDescription>(node.GetString("type", string.Empty), node));
            }

            VisibleStatusDescriptions = new List<EnableStatusDescription>();
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("visible_status_checkers"))
            {
                VisibleStatusDescriptions.Add(BuildTypedDescription<EnableStatusDescription>(node.GetString("type", string.Empty), node));
            }
        }
    }
}
