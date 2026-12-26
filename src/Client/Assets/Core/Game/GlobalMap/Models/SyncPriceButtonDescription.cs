// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.SyncPriceButtonDescription
using Extensions;

namespace Assets.Core.Game.GlobalMap.Models
{
    public sealed class SyncPriceButtonDescription : global::Assets.Core.Models.Description.Description, global::Assets.Core.UI.Common.PriceView.ISyncPriceButtonProvider
    {
        public enum Color
        {
            Blue = 0,
            Orange = 1,
        }

        // PORTED_RVA: 0x4847fc0
        public string SyncPriceActionId { get; }

        // PORTED_RVA: 0x4847fc8
        public string TitleTerm { get; }

        // PORTED_RVA: 0x4847fd0
        public global::Assets.Core.Models.DomainSpecificLanguage.Labels.ILabel CaptionTerm { get; }

        // PORTED_RVA: 0x4847fd8
        public bool ShowIcon { get; }

        // PORTED_RVA: 0x4847fe0
        public global::Assets.Core.Game.GlobalMap.Models.SyncPriceButtonDescription.Color ButtonColor { get; }

        // PORTED_RVA: 0x4847fe8
        public global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement VisibilityRequirement { get; }

        // PORTED_RVA: 0x4841e50
        public SyncPriceButtonDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            SyncPriceActionId = descrNode.GetString("sync_price_action_id", "");
            TitleTerm = descrNode.GetString("title_term", "");
            CaptionTerm = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Models.DomainSpecificLanguage.Labels.ILabel>(descrNode.GetValue<object>("caption_term"));
            ShowIcon = descrNode.GetBool("show_icon", true);
            string buttonColor = descrNode.GetString("button_color", "blue");
            if (buttonColor == "blue")
            {
                ButtonColor = Color.Blue;
            }
            else if (buttonColor == "orange")
            {
                ButtonColor = Color.Orange;
            }
            else
            {
                throw new global::System.ArgumentOutOfRangeException();
            }
            VisibilityRequirement = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement>(descrNode.TryGetNode("visibility_requirement"));
        }
    }
}
