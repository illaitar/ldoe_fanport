// PORTED_CLASS: Assets.Core.Models.FishingFacilities.FishingFacilityDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.FishingFacilities
{
    public class FishingFacilityDescription : global::Assets.Core.Models.Description.Description
    {
        public IAmount Volume { get; }
        public string RandomId { get; }
        public Descriptions<FishDescription> Fishes { get; }

        // PORTED_RVA: 0x5dd3648
        public FishingFacilityDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            Volume = BuildTypedDescription<IAmount>(descrNode.GetValue("volume", (object)0));
            RandomId = descrNode.GetString("random_id", "");
            Fishes = new Descriptions<FishDescription>();
            foreach (KeyValuePair<string, object> pair in descrNode.GetNode("fishes"))
            {
                Fishes[pair.Key] = new FishDescription(pair.Key, (IDictionary<string, object>)pair.Value);
            }
        }
    }
}
