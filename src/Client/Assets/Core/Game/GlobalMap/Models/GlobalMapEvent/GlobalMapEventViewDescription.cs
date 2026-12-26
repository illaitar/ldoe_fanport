// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.GlobalMapEventViewDescription
using Extensions;

namespace Assets.Core.Game.GlobalMap.Models.GlobalMapEvent
{
    public class GlobalMapEventViewDescription : global::Assets.Core.Models.Description.Description
    {
        private readonly bool _isSeason;

        // PORTED_RVA: 0x484a4e8
        public string ContentViewId { get; }

        // PORTED_RVA: 0x484a4f0
        public string DialogId { get; }

        // PORTED_RVA: 0x484765c
        public GlobalMapEventViewDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ContentViewId = descrNode.GetString("content_view_id", "");
            _isSeason = descrNode.GetBool("is_season", false);
            DialogId = descrNode.GetString("dialog_id", _isSeason ? "season_emergence" : "emergence");
        }
    }
}
