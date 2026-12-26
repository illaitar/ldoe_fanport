// PORTED_CLASS: Assets.Core.Game.Features.InfoView.InfoDialogDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Features.InfoView
{
    public class InfoDialogDescription : Description
    {
        public bool IsEnabled;
        public string TargetDialogId;
        public string AnalyticsCategory;
        public string AnalyticsAction;
        public string AnalyticsSublabel;
        public string HeaderCaptionTerm;
        public string SubTitleCaptionTerm;
        public string BottomCaptionTerm;
        public bool IsManualList;
        public string BlackListId;

        // PORTED_RVA: 0x4865dd8
        public bool HasAnalytics => !string.IsNullOrEmpty(AnalyticsCategory) && !string.IsNullOrEmpty(AnalyticsAction);

        // PORTED_RVA: 0x4865e14
        public IDictionary<string, object> Params { get; }

        // PORTED_RVA: 0x4865e1c
        public InfoDialogDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IsEnabled = descrNode.GetBool("enabled", false);
            TargetDialogId = descrNode.GetString("target_dialog_id", string.Empty);
            HeaderCaptionTerm = descrNode.GetString("header_caption", string.Empty);
            SubTitleCaptionTerm = descrNode.GetString("sub_title_caption", string.Empty);
            BottomCaptionTerm = descrNode.GetString("bottom_caption", string.Empty);
            AnalyticsCategory = descrNode.GetString("analytics_category", string.Empty);
            AnalyticsAction = descrNode.GetString("analytics_action", string.Empty);
            AnalyticsSublabel = descrNode.GetString("analytics_sublabel", string.Empty);
            Params = RawNodeDetacher.DetachRawNode(descrNode.TryGetNode("params"));
            IsManualList = descrNode.GetBool("is_manual_list", false);
            BlackListId = descrNode.GetString("black_list_id", "default");
        }
    }
}
