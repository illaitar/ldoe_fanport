// PORTED_CLASS: Assets.Core.Models.Builder.BuilderCategories.Descriptions.InfoPanelDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Builder.BuilderCategories.Descriptions
{
    public class InfoPanelDescription : Description.Description
    {
        // PORTED_RVA: 0x5f34f18
        public bool ShowInfoPanel { get; }
        // PORTED_RVA: 0x5f34f20
        public string LevelTerm { get; }
        // PORTED_RVA: 0x5f34f28
        public string LimitTerm { get; }
        // PORTED_RVA: 0x5f34f30
        public string LevelResourceId { get; }
        // PORTED_RVA: 0x5f34f38
        public string LimitResourceId { get; }

        // PORTED_RVA: 0x5f34f40
        public InfoPanelDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ShowInfoPanel = descrNode.GetBool("show_info_panel", false);
            LevelTerm = descrNode.GetString("level_term", string.Empty);
            LimitTerm = descrNode.GetString("limit_term", string.Empty);
            LevelResourceId = descrNode.GetString("level_resource_id", string.Empty);
            LimitResourceId = descrNode.GetString("limit_resource_id", string.Empty);
        }
    }
}
