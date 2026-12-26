// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.GlobalMapLocationExitNotifiesViewDescription
using Extensions;

namespace Assets.Core.Game.GlobalMap.Models
{
    public class GlobalMapLocationExitNotifiesViewDescription
    {
        // PORTED_RVA: 0x4842830
        public string RequirementId { get; }

        // PORTED_RVA: 0x4842838
        public string ContentId { get; }

        // PORTED_RVA: 0x4842840
        public GlobalMapLocationExitNotifiesViewDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            RequirementId = descrNode.GetString("requirement_id", "");
            ContentId = descrNode.GetString("content_id", "");
        }
    }
}
