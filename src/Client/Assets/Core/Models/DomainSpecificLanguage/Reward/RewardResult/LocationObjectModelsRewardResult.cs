// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.LocationObjectModelsRewardResult
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult
{
    public class LocationObjectModelsRewardResult : RewardResult
    {
        // PORTED_RVA: 0x473b734
        // PORTED_RVA: 0x473b73c
        public List<LocationObjectModel> Models { get; private set; }

        // PORTED_RVA: 0x472cd38
        public LocationObjectModelsRewardResult(string type, List<LocationObjectModel> models)
            : base(type)
        {
            Models = models;
        }

        // PORTED_RVA: 0x472cdac
        public void Add(LocationObjectModel model)
        {
            Models.Add(model);
        }
    }
}
