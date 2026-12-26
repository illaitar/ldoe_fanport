// PORTED_CLASS: Assets.Core.Models.FishingFacilities.FishRewards.FishRaritiesDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.FishingFacilities.FishRewards
{
    public class FishRaritiesDescription : global::Assets.Core.Models.Description.Description
    {
        public string ResourceForNotifyId { get; }
        public List<FishRareDescription> Rarities { get; }

        // PORTED_RVA: 0x5dd3c64
        public FishRaritiesDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            ResourceForNotifyId = descrNode.GetString("resource_for_notify_id", "");
            Rarities = new List<FishRareDescription>();
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("rarities"))
            {
                Rarities.Add(new FishRareDescription("", node));
            }
        }
    }
}
