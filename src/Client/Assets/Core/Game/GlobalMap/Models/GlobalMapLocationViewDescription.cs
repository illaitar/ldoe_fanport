// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.GlobalMapLocationViewDescription
using Extensions;

namespace Assets.Core.Game.GlobalMap.Models
{
    public class GlobalMapLocationViewDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.GlobalMapLocationViewDescription/SpeechEntry
        public readonly struct SpeechEntry
        {
            // PORTED_RVA: 0x48448f4
            public string Text { get; }

            // PORTED_RVA: 0x48448fc
            public float Duration { get; }

            // PORTED_RVA: 0x4844904
            public int Weight { get; }

            // PORTED_RVA: 0x484448c
            public SpeechEntry(string text, float duration, int weight)
            {
                Text = text;
                Duration = duration;
                Weight = weight;
            }
        }

        // PORTED_RVA: 0x4842bec
        public int SpeechMax { get; }

        // PORTED_RVA: 0x4842bf4
        public global::System.Collections.Generic.IReadOnlyList<global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationViewDescription.SpeechEntry> Speeches { get; }

        // PORTED_RVA: 0x4842bfc
        public float SpeechInterval { get; }

        // PORTED_RVA: 0x4842c04
        public global::Assets.Core.Models.DomainSpecificLanguage.Labels.ILabel Name { get; }

        // PORTED_RVA: 0x4842c0c
        public string Icon { get; }

        // PORTED_RVA: 0x4842c14
        public global::Assets.Core.Models.DomainSpecificLanguage.Labels.ILabel LargeIcon { get; }

        // PORTED_RVA: 0x4842c1c
        public string Event { get; }

        // PORTED_RVA: 0x4842c24
        public string Event3dModel { get; }

        // PORTED_RVA: 0x4842c2c
        public string RequiredRecipe { get; }

        // PORTED_RVA: 0x4842c34
        public string RequiredPerk { get; }

        // PORTED_RVA: 0x4842c3c
        public string CustomDescriptionText { get; }

        // PORTED_RVA: 0x4842c44
        public string CustomTimeAmountId { get; }

        // PORTED_RVA: 0x4842c4c
        public string CooldownTimerResource { get; }

        // PORTED_RVA: 0x4842c54
        public string AnaliticsId { get; }

        // PORTED_RVA: 0x4842c5c
        public string TutorialPointContentId { get; }

        // PORTED_RVA: 0x4842c64
        public string ResourceAutoId { get; }

        // PORTED_RVA: 0x4842c6c
        public string AutoCooldownTsResourceId { get; }

        // PORTED_RVA: 0x4842c74
        public string AutoRequirementDescription { get; }

        // PORTED_RVA: 0x4842c7c
        public string TipsCategory { get; }

        // PORTED_RVA: 0x4842c84
        public int TierLevel { get; }

        // PORTED_RVA: 0x4842c8c
        public bool Enemy { get; }

        // PORTED_RVA: 0x4842c94
        public bool HideTimer { get; }

        // PORTED_RVA: 0x4842c9c
        public bool IsCustomTimer { get; }

        // PORTED_RVA: 0x4842ca4
        public bool IsRepeatable { get; }

        // PORTED_RVA: 0x4842cac
        public bool IsVisible { get; }

        // PORTED_RVA: 0x4842cb4
        public global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement CanAuto { get; }

        // PORTED_RVA: 0x4842cbc
        public bool IsWatchtower { get; }

        // PORTED_RVA: 0x4842cc4
        public global::System.Collections.Generic.List<int> Temperature { get; }

        // PORTED_RVA: 0x4842ccc
        public global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationStatsViewDescription Stats { get; }

        // PORTED_RVA: 0x4842cd4
        public global::System.Collections.Generic.IReadOnlyDictionary<string, global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationViewOverrideDescription> ViewOverrides { get; }

        // PORTED_RVA: 0x4842cdc
        public global::System.Collections.Generic.List<global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationExitNotifiesViewDescription> ExitNotifies { get; }

        // PORTED_RVA: 0x4842ce4
        public global::System.Collections.Generic.IList<global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationVisualEffectDescription> GlobalMapEffects { get; }

        // PORTED_RVA: 0x4842cec
        public global::System.Collections.Generic.IList<global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationEffectDescription> LocationEffects { get; }

        // PORTED_RVA: 0x4842cf4
        public bool ShowWarningInfo { get; }

        // PORTED_RVA: 0x4842cfc
        public string WarningInfoTerm { get; }

        // PORTED_RVA: 0x4842d04
        public string WarningInfoImage { get; }

        // PORTED_RVA: 0x4836c6c
        public global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationViewOverrideDescription TryGetViewOverride(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return null;
            }
            return ViewOverrides.TryGetValue(key, out global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationViewOverrideDescription value) ? value : null;
        }

        // PORTED_RVA: 0x4842d0c
        public GlobalMapLocationViewDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Name = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Models.DomainSpecificLanguage.Labels.ILabel>(descrNode.GetValue<object>("name"));
            Icon = descrNode.GetString("icon", "");
            LargeIcon = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Models.DomainSpecificLanguage.Labels.ILabel>(descrNode.GetValue<object>("large_icon"));
            Event = descrNode.GetString("event", "");
            Event3dModel = descrNode.GetString("event_3d_model", "");
            TierLevel = descrNode.GetInt("tier_level", 0);
            RequiredRecipe = descrNode.GetString("required_recipe", "");
            RequiredPerk = descrNode.GetString("required_perk", "");
            CustomDescriptionText = descrNode.GetString("custom_description_text", "");
            ResourceAutoId = descrNode.GetString("resource_auto_id", "");
            AutoCooldownTsResourceId = descrNode.GetString("auto_cooldown_ts_resource_id", "");
            Enemy = descrNode.GetBool("enemy", false);
            HideTimer = descrNode.GetBool("hide_timer", false);
            IsCustomTimer = descrNode.GetBool("is_custom_timer", false);
            IsRepeatable = descrNode.GetBool("is_repeatable", false);
            CustomTimeAmountId = descrNode.GetString("custom_time_amount_id", "");
            SpeechMax = descrNode.GetInt("speech_max", 0);
            SpeechInterval = descrNode.GetFloat("speech_interval", 0f);
            global::System.Collections.Generic.IList<global::System.Collections.Generic.IDictionary<string, object>> speechNodes = descrNode.GetNodeList("speeches");
            global::System.Collections.Generic.List<SpeechEntry> speeches = new global::System.Collections.Generic.List<SpeechEntry>(speechNodes.Count);
            foreach (global::System.Collections.Generic.IDictionary<string, object> speechNode in speechNodes)
            {
                speeches.Add(new SpeechEntry(
                    speechNode.GetString("text", ""),
                    speechNode.GetFloat("duration", 0f),
                    speechNode.GetInt("weight", 0)));
            }
            Speeches = speeches;
            Temperature = descrNode.GetIntList("temperature");
            if (Temperature.Count < 2)
            {
                Temperature = new global::System.Collections.Generic.List<int> { 5, 26 };
            }
            Stats = new global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationStatsViewDescription(descrNode.TryGetNode("stats"));
            AnaliticsId = descrNode.GetString("analitics_id", "");
            TipsCategory = descrNode.GetString("tips_category", "default");
            CooldownTimerResource = descrNode.GetString("cooldown_timer_resource", "");
            global::System.Collections.Generic.IDictionary<string, object> overridesNode = descrNode.TryGetNode("view_overrides");
            global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationViewOverrideDescription> overrides = new global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationViewOverrideDescription>(overridesNode.Count);
            foreach (string key in overridesNode.Keys)
            {
                overrides.Add(key, new global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationViewOverrideDescription(overridesNode.GetNode(key)));
            }
            ViewOverrides = overrides;
            global::System.Collections.Generic.IList<global::System.Collections.Generic.IDictionary<string, object>> exitNotifyNodes = descrNode.GetNodeList("exit_notifies");
            ExitNotifies = new global::System.Collections.Generic.List<global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationExitNotifiesViewDescription>(exitNotifyNodes.Count);
            foreach (global::System.Collections.Generic.IDictionary<string, object> exitNotifyNode in exitNotifyNodes)
            {
                ExitNotifies.Add(new global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationExitNotifiesViewDescription(exitNotifyNode));
            }
            IsVisible = descrNode.GetBool("is_visible", true);
            IsWatchtower = descrNode.GetBool("is_watchtower", false);
            TutorialPointContentId = descrNode.GetString("tutorial_point_content_id", "");
            CanAuto = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement>(descrNode.GetValue("can_auto", (object)false));
            AutoRequirementDescription = descrNode.GetString("auto_requirement_description", "");
            GlobalMapEffects = CreateDescriptionList<global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationVisualEffectDescription>(descrNode.GetNodeList("global_map_effects"));
            LocationEffects = CreateDescriptionList<global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationEffectDescription>(descrNode.GetNodeList("location_effects"));
            ShowWarningInfo = descrNode.GetBool("show_warning_info", false);
            WarningInfoTerm = descrNode.GetString("warning_info_term", "global_map_full_drop");
            WarningInfoImage = descrNode.GetString("warning_info_image", "UI/Icon_inventary_full_drop");
        }
    }
}
