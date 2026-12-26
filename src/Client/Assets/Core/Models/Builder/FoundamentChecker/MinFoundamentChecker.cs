// PORTED_CLASS: Assets.Core.Models.Builder.FoundamentChecker.MinFoundamentChecker
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Extensions;

namespace Assets.Core.Models.Builder.FoundamentChecker
{
    public class MinFoundamentChecker : FoundamentChecker
    {
        private readonly string _foundamentId;
        private readonly int _minimumLevelRequirement;

        // PORTED_RVA: 0x5ed957c
        public int MinimumLevelRequirement => _minimumLevelRequirement;

        // PORTED_RVA: 0x5ed9584
        public MinFoundamentChecker(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _foundamentId = descrNode.GetString("foundament_id", "default");
            _minimumLevelRequirement = descrNode.GetInt("minimum_level_requirement", 0);
        }

        // PORTED_RVA: 0x5ed9648
        public override bool Check(IGradableBuilding foundament)
        {
            if (foundament != null && foundament.Id == _foundamentId)
            {
                return foundament.GradeIndex + 1 >= _minimumLevelRequirement;
            }
            return false;
        }
    }
}
