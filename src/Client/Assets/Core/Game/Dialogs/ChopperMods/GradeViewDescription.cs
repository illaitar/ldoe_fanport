// PORTED_CLASS: Assets.Core.Game.Dialogs.ChopperMods.GradeViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.ChopperMods
{
    public class GradeViewDescription
    {
        // PORTED_RVA: 0x526fc58
        // PORTED_RVA: 0x526fc60
        public int Grade { get; private set; }

        // PORTED_RVA: 0x526fc68
        // PORTED_RVA: 0x526fc70
        public string UnlockGradeRewardId { get; private set; }

        // PORTED_RVA: 0x526fc78
        // PORTED_RVA: 0x526fc80
        public float RequiredResourceAmount { get; private set; }

        // PORTED_RVA: 0x526fc88
        public GradeViewDescription(IDictionary<string, object> descrNode)
        {
            Grade = descrNode.GetInt("grade", 0);
            UnlockGradeRewardId = descrNode.GetString("grade_reward_id", "");
            RequiredResourceAmount = descrNode.GetFloat("required_resource_amount", 0f);
        }
    }
}
