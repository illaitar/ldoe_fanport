// PORTED_CLASS: Assets.Core.Game.Battle.BehaviourNodeRequirementCondition
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Users;
using Extensions;
using fastJSON;

namespace Assets.Core.Game.Battle
{
    public class BehaviourNodeRequirementCondition : TypedDescription, IBehaviourConditionDescription
    {
        public string RequirementId;
        public bool UseRawData;
        public string RawData;
        private IRequirement _rawRequirement;

        // PORTED_RVA: 0x4a48040
        public BehaviourNodeRequirementCondition(IDictionary<string, object> descrNode)
            : base(descrNode.GetString("id", ""), descrNode)
        {
            RequirementId = descrNode.GetString("requirement", "");
            UseRawData = descrNode.GetBool("use_raw", false);
            RawData = descrNode.GetString("raw_data", "");
            if (UseRawData)
            {
                IDictionary<string, object> node = EmptyRaw.Default;
                if (!string.IsNullOrEmpty(RawData))
                {
                    node = JSON.Parse(RawData) as Dictionary<string, object>;
                }

                _rawRequirement = BuildTypedDescription<IRequirement>(node);
            }
        }

        // PORTED_RVA: 0x4a482bc
        public bool Check(Player player)
        {
            if (UseRawData)
            {
                return _rawRequirement.Check(player, null);
            }

            return player.Context.References.Requirements[RequirementId].Requirement.Check(player, null);
        }
    }
}
