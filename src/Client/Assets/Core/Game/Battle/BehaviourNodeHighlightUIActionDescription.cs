// PORTED_CLASS: Assets.Core.Game.Battle.BehaviourNodeHighlightUIActionDescription
using System.Collections.Generic;
using Assets.Core.Game.Battle.Gui.UIHighlightTips;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Battle
{
    public class BehaviourNodeHighlightUIActionDescription : BehaviourNodeActionDescription
    {
        public string UI;
        public UIHighlightType HighlightType;

        // PORTED_RVA: 0x4a43a30
        public BehaviourNodeHighlightUIActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            UI = descrNode.GetString("ui", "");
            HighlightType = (UIHighlightType)descrNode.GetInt("highlight_type", 0);
        }

        // PORTED_RVA: 0x4a43af4
        public override bool Do(Player player)
        {
            return player.Context.ModelView.UIHighlightTipModelView.HighlightTip(new UIHighlightTipDescription(UI, HighlightType));
        }
    }
}
