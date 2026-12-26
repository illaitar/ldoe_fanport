using System.Collections.Generic;
using Extensions;

namespace Core.Game.Input.View
{
    public class SingleControlViewDescription
    {
        public string ActionMapName { get; }
        public string ActionName { get; }
        public string CompositePart { get; }
        public string LocalizationTerm { get; }

        public SingleControlViewDescription(IDictionary<string, object> descrNode)
        {
            ActionMapName = descrNode.GetString("action_map", "");
            ActionName = descrNode.GetString("action", "");
            CompositePart = descrNode.GetString("composite_part", "");
            LocalizationTerm = descrNode.GetString("localization_term", "");
        }
    }
}
