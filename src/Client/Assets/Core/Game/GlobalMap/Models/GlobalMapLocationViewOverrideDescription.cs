// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.GlobalMapLocationViewOverrideDescription
using Extensions;

namespace Assets.Core.Game.GlobalMap.Models
{
    public class GlobalMapLocationViewOverrideDescription
    {
        // PORTED_RVA: 0x484490c
        public global::Assets.Core.Models.DomainSpecificLanguage.Labels.ILabel Name { get; }

        // PORTED_RVA: 0x4844914
        public global::Assets.Core.Models.DomainSpecificLanguage.Labels.ILabel LargeIcon { get; }

        // PORTED_RVA: 0x484491c
        public global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationStatsViewDescription Stats { get; }

        // PORTED_RVA: 0x4844924
        public string Event3dModel { get; }

        // PORTED_RVA: 0x484492c
        public global::System.Nullable<bool> ShowWarningInfo { get; }

        // PORTED_RVA: 0x4844934
        public string WarningInfoTerm { get; }

        // PORTED_RVA: 0x484493c
        public string WarningInfoImage { get; }

        // PORTED_RVA: 0x48444c4
        public GlobalMapLocationViewOverrideDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            Name = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Models.DomainSpecificLanguage.Labels.ILabel>(descrNode.GetValue<object>("name"));
            LargeIcon = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Models.DomainSpecificLanguage.Labels.ILabel>(descrNode.GetValue<object>("large_icon"));
            Stats = new global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationStatsViewDescription(descrNode.TryGetNode("stats"));
            Event3dModel = descrNode.GetString("event_3d_model", "");
            ShowWarningInfo = descrNode.ContainsKey("show_warning_info")
                ? new bool?(descrNode.GetBool("show_warning_info", false))
                : null;
            WarningInfoTerm = descrNode.GetString("warning_info_term", "");
            WarningInfoImage = descrNode.GetString("warning_info_image", "");
        }
    }
}
