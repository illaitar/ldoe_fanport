// PORTED_CLASS: Assets.Core.Models.NewMercenaries.Battler.BattlerMissionDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.NewMercenaries.Battler
{
    public class BattlerMissionDescription : global::Assets.Core.Models.Description.Description
    {
        public IReward ChangeLocationReward { get; }
        public int MissionLevel { get; }
        public bool IsRegular { get; }
        public IReward RegularReward { get; }
        public IReward CompleteReward { get; }
        public IReward DefeatReward { get; }
        public string NextMissionId { get; }
        public IRequirement RepeatMissionRequirement { get; }
        public List<string> Threats { get; }
        public IDictionary<string, string> ObjectToSlot { get; }

        // PORTED_RVA: 0x5cc8228
        public BattlerMissionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IsRegular = descrNode.GetBool("is_regular", false);
            MissionLevel = descrNode.GetInt("level", -1);
            ChangeLocationReward = BuildTypedDescription<IReward>(descrNode.GetNode("change_location_reward"));
            RegularReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("regular_reward"));
            CompleteReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("complete_reward"));
            DefeatReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("defeat_reward"));
            NextMissionId = descrNode.GetString("next_mission_id", "");
            Threats = descrNode.GetStringList("threats");
            ObjectToSlot = descrNode.GetDictionaryStringString("object_to_slot");
            RepeatMissionRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("repeat_mission_requirement"));
        }
    }
}
