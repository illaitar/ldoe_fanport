// PORTED_CLASS: Client.Models.Users.EventModel.SimpleAvailabilityProviderDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.GlobalTimers;
using Assets.Core.Models.Users;
using Extensions;

namespace Client.Models.Users.EventModel
{
    public sealed class SimpleAvailabilityProviderDescription : TypedDescription, IAvailabilityProviderDescription
    {
        // PORTED_RVA: 0x4a20a38
        public IGlobalTimerDescription GlobalTimer { get; }

        // PORTED_RVA: 0x4a20a40
        public bool TutorCompletionRequired { get; }

        // PORTED_RVA: 0x4a20a48
        public string TutorQuest { get; }

        // PORTED_RVA: 0x4a20a50
        public string TutorBoolFlag { get; }

        // PORTED_RVA: 0x4a20a58
        public string CustomCompletionQuest { get; }

        // PORTED_RVA: 0x4a20a60
        public string CustomCompletionTask { get; }

        // PORTED_RVA: 0x4a20a68
        public int? PlayerLevelRequired { get; }

        // PORTED_RVA: 0x4a20a70
        public string PlayerLevelResource { get; }

        // PORTED_RVA: 0x4a20a78
        public IRequirement CustomRequirement { get; }

        // PORTED_RVA: 0x4a20a80
        public SimpleAvailabilityProviderDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            GlobalTimer = descrNode.ContainsKey("global_timer")
                ? BuildTypedDescription<IGlobalTimerDescription>(string.Empty, descrNode.GetNode("global_timer"))
                : null;
            TutorCompletionRequired = descrNode.GetBool("tutor_completion_required", false);
            TutorQuest = descrNode.GetString("tutor_quest", "tutor_ch_3_quest_3");
            TutorBoolFlag = descrNode.GetString("tutor_bool_flag", "trophy_road_tutorial_complete");
            CustomCompletionQuest = descrNode.GetString("custom_completion_quest", string.Empty);
            CustomCompletionTask = descrNode.GetString("custom_completion_task", string.Empty);
            PlayerLevelRequired = descrNode.ContainsKey("player_level_required")
                ? descrNode.GetInt("player_level_required", 30)
                : (int?)null;
            PlayerLevelResource = descrNode.GetString("player_level_resource", "experience");
            CustomRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("custom_requirement"));
        }

        // PORTED_RVA: 0x4a20ea8
        public IAvailabilityObserver CreateObserver(string globalTimerId, Player player)
        {
            return new SimpleAvailabilityObserver(globalTimerId, player, this);
        }

        // PORTED_RVA: 0x4a211f8
        public string GetGlobalTimerId(string eventModelId)
        {
            return "event_model." + eventModelId;
        }
    }
}
