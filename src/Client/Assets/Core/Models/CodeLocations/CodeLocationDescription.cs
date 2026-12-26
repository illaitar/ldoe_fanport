// PORTED_CLASS: Assets.Core.Models.CodeLocations.CodeLocationDescription
using System.Collections.Generic;
using Extensions;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Identified;

namespace Assets.Core.Models.CodeLocations
{
    public class CodeLocationDescription : Description.Description, ICodeLocationDescription, IDescription, IIdentified
    {
        // PORTED_RVA: 0x5e37634
        public int CodeLength { get; }

        // PORTED_RVA: 0x5e3763c
        public long Period { get; }

        // PORTED_RVA: 0x5e37644
        public IReward EnterReward { get; }

        // PORTED_RVA: 0x5e3764c
        public double ReceiverProbability { get; }

        // PORTED_RVA: 0x5e37654
        public string GlobalMapLocation { get; }

        // PORTED_RVA: 0x5e3765c
        public List<int> Levels { get; }

        // PORTED_RVA: 0x5e37664
        public CodeLocationDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            CodeLength = descrNode.GetInt("code_length");
            Period = descrNode.GetLong("period");
            EnterReward = BuildTypedDescription<IReward>(descrNode.GetNode("enter_reward"));
            ReceiverProbability = descrNode.GetDouble("receiver_probability");
            GlobalMapLocation = descrNode.GetString("global_map_location", "");
            Levels = descrNode.GetIntList("levels");
        }
    }
}
