// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.GlobalMapLocationStatsViewDescription
using Extensions;

namespace Assets.Core.Game.GlobalMap.Models
{
    public class GlobalMapLocationStatsViewDescription
    {
        // PORTED_RVA: 0x4842b34
        public global::System.Collections.Generic.List<string> Threat { get; }

        // PORTED_RVA: 0x4842b3c
        public global::System.Collections.Generic.List<string> Loot { get; }

        // PORTED_RVA: 0x4842b44
        public GlobalMapLocationStatsViewDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            Threat = descrNode.GetStringList("threat");
            Loot = descrNode.GetStringList("loot");
        }
    }
}
