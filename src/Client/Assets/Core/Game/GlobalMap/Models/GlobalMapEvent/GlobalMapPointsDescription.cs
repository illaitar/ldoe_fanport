// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.GlobalMapPointsDescription
using Extensions;

namespace Assets.Core.Game.GlobalMap.Models.GlobalMapEvent
{
    public class GlobalMapPointsDescription
    {
        // PORTED_RVA: 0x484a4f8
        public global::System.Collections.Generic.List<global::UnityEngine.Vector2> Points { get; }

        // PORTED_RVA: 0x484a500
        public global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<int>> Groups { get; }

        // PORTED_RVA: 0x483fc30
        public GlobalMapPointsDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            Points = descrNode.GetVector2List("points");
            global::System.Collections.Generic.IDictionary<string, object> groupsNode = descrNode.GetNode("groups");
            Groups = new global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<int>>();
            foreach (global::System.Collections.Generic.KeyValuePair<string, object> pair in groupsNode)
            {
                Groups[pair.Key] = groupsNode.GetIntList(pair.Key);
            }
        }
    }
}
