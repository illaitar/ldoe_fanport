// PORTED_CLASS: Assets.Core.Models.Companions.CompanionCampDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionCampDescription : global::Assets.Core.Models.Description.Description
    {
        private readonly Dictionary<string, CompanionLocationCampDescription> _locations = new Dictionary<string, CompanionLocationCampDescription>();

        // PORTED_RVA: 0x44f4708
        public string FurnitureId { get; }

        // PORTED_RVA: 0x44f4710
        public string BrainProducerId { get; }

        // PORTED_RVA: 0x44f4718
        public IReadOnlyDictionary<string, CompanionLocationCampDescription> Locations => _locations;

        // PORTED_RVA: 0x44f4720
        public CompanionCampDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            FurnitureId = descrNode.GetString("furniture", string.Empty);
            BrainProducerId = descrNode.GetString("brain", string.Empty);
            IDictionary<string, object> locationsNode = descrNode.TryGetNode("locations");
            if (locationsNode != null)
            {
                foreach (string key in locationsNode.Keys)
                {
                    _locations.Add(key, new CompanionLocationCampDescription(key, locationsNode.GetNode(key)));
                }
            }
        }

        // PORTED_RVA: 0x44f4cbc
        public IEnumerable<string> GetBrainProducerIds()
        {
            if (!string.IsNullOrEmpty(BrainProducerId))
            {
                yield return BrainProducerId;
            }
            foreach (CompanionLocationCampDescription location in _locations.Values)
            {
                if (!string.IsNullOrEmpty(location.BrainProducerId))
                {
                    yield return location.BrainProducerId;
                }
            }
        }
    }
}
