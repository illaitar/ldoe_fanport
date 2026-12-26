// PORTED_CLASS: Assets.Core.Models.Users.NewPlayerBuffDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.Users
{
    public sealed class NewPlayerBuffDescription : Description.Description
    {
        // PORTED_RVA: 0x5f90410
        public string EffectId { get; }
        // PORTED_RVA: 0x5f90418
        public int MaxPlayerLevel { get; }
        // PORTED_RVA: 0x5f90420
        public double ExperienceToDecreaseLevel { get; }
        // PORTED_RVA: 0x5f90428
        public bool CarryOverExperience { get; }
        // PORTED_RVA: 0x5f90430
        public IRequirement IncreaseLevelRequirement { get; }

        // PORTED_RVA: 0x5f90438
        public NewPlayerBuffDescription(IDictionary<string, object> descrNode)
            : base("new_player_buff_model", descrNode)
        {
            EffectId = descrNode.GetString("effect_id", "");
            MaxPlayerLevel = descrNode.GetInt("max_player_level", 0);
            ExperienceToDecreaseLevel = descrNode.GetDouble("experience_to_decrease_level", 0d);
            CarryOverExperience = descrNode.GetBool("carry_over_experience", true);
            IncreaseLevelRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("increase_level_requirement"));
        }
    }
}
