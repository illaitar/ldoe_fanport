// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.HardMode.LabReputationItemsViewDescription
namespace Assets.Core.Game.Dialogs.Inventory.HardMode
{
    public class LabReputationItemsViewDescription
    {
        public string TitleIcon
        {
            // PORTED_RVA: 0x50c4698
            get;
        }

        public string TitleLabel
        {
            // PORTED_RVA: 0x50c46a0
            get;
        }

        public string DescriptionIcon
        {
            // PORTED_RVA: 0x50c46a8
            get;
        }

        public string DescriptionTitle
        {
            // PORTED_RVA: 0x50c46b0
            get;
        }

        public string DescriptionText
        {
            // PORTED_RVA: 0x50c46b8
            get;
        }

        public string RewardsAvailableTerm
        {
            // PORTED_RVA: 0x50c46c0
            get;
        }

        public global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement RewardsAvailableRequirement
        {
            // PORTED_RVA: 0x50c46c8
            get;
        }

        public string ExperienceResourceId
        {
            // PORTED_RVA: 0x50c46d0
            get;
        }

        public bool IsShowProgress
        {
            // PORTED_RVA: 0x50c46d8
            get;
        }

        public string StackToResourceExchangesCategory
        {
            // PORTED_RVA: 0x50c46e0
            get;
        }

        public global::System.Collections.Generic.List<string> Stacks
        {
            // PORTED_RVA: 0x50c46e8
            get;
        }

        public global::UnityEngine.Color NotifyColor
        {
            // PORTED_RVA: 0x50c46f0
            get;
        }

        public global::System.Collections.Generic.List<string> StacksImages
        {
            // PORTED_RVA: 0x50c46fc
            get;
        }

        public global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement DropCellInteractRequirement
        {
            // PORTED_RVA: 0x50c4704
            get;
        }

        public string ButtonActionId
        {
            // PORTED_RVA: 0x50c470c
            get;
        }

        public string ButtonTerm
        {
            // PORTED_RVA: 0x50c4714
            get;
        }

        public global::Assets.Core.Models.DomainSpecificLanguage.Labels.ILabel LevelLabel
        {
            // PORTED_RVA: 0x50c471c
            get;
        }

        public global::UnityEngine.Color ProgressBarColor
        {
            // PORTED_RVA: 0x50c4724
            get;
        }

        public global::UnityEngine.Color ProgressTextColor
        {
            // PORTED_RVA: 0x50c4730
            get;
        }

        // PORTED_RVA: 0x50c473c
        public LabReputationItemsViewDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            TitleIcon = global::Extensions.RawNodeExtension.GetString(descrNode, "title_icon", string.Empty);
            TitleLabel = global::Extensions.RawNodeExtension.GetString(descrNode, "title_label", string.Empty);
            DescriptionIcon = global::Extensions.RawNodeExtension.GetString(descrNode, "description_icon", string.Empty);
            DescriptionTitle = global::Extensions.RawNodeExtension.GetString(descrNode, "description_title", string.Empty);
            DescriptionText = global::Extensions.RawNodeExtension.GetString(descrNode, "description_text", string.Empty);
            RewardsAvailableTerm = global::Extensions.RawNodeExtension.GetString(descrNode, "rewards_available_term", string.Empty);
            RewardsAvailableRequirement = BuildRequirement(global::Extensions.RawNodeExtension.TryGetNode(descrNode, "rewards_available_requirement"));
            DropCellInteractRequirement = BuildRequirement(global::Extensions.RawNodeExtension.TryGetNode(descrNode, "drop_cell_interact_requirement"));
            ExperienceResourceId = global::Extensions.RawNodeExtension.GetString(descrNode, "experience_resource_id", string.Empty);
            IsShowProgress = global::Extensions.RawNodeExtension.GetBool(descrNode, "is_show_progress", false);
            StackToResourceExchangesCategory = global::Extensions.RawNodeExtension.GetString(descrNode, "stack_to_resource_exchanges_category_id", string.Empty);
            Stacks = global::Extensions.RawNodeExtension.GetStringList(descrNode, "stacks");
            NotifyColor = global::Extensions.RawNodeExtension.GetColor32(descrNode, "notify_color", new global::UnityEngine.Color32(0, 0, 0, 0));
            StacksImages = global::Extensions.RawNodeExtension.GetStringList(descrNode, "stack_images");
            ButtonActionId = global::Extensions.RawNodeExtension.GetString(descrNode, "button_action_id", string.Empty);
            ButtonTerm = global::Extensions.RawNodeExtension.GetString(descrNode, "button_term", "sync_ui_pvp_battle_start");
            LevelLabel = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Models.DomainSpecificLanguage.Labels.ILabel>(global::Extensions.RawNodeExtension.GetValue<object>(descrNode, "level_label"));
            ProgressBarColor = global::Extensions.RawNodeExtension.GetColor32(descrNode, "progress_bar_color", new global::UnityEngine.Color32(10, 178, 177, 255));
            ProgressTextColor = global::Extensions.RawNodeExtension.GetColor32(descrNode, "progress_text_color", new global::UnityEngine.Color32(0, 206, 204, 204));
        }

        // PORTED_RVA: 0x50c4d54
        private global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement BuildRequirement(global::System.Collections.Generic.IDictionary<string, object> requirementNode)
        {
            return global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement>(
                global::Extensions.RawNodeExtension.GetString(requirementNode, "type", string.Empty),
                requirementNode);
        }

        // PORTED_RVA: 0x50c4e94
        private global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount BuildAmount(global::System.Collections.Generic.IDictionary<string, object> amountNode)
        {
            return global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount>(
                global::Extensions.RawNodeExtension.GetString(amountNode, "type", string.Empty),
                amountNode);
        }
    }
}
