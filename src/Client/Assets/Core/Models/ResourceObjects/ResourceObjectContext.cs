// PORTED_CLASS: Assets.Core.Models.ResourceObjects.ResourceObjectContext
using Assets.Core.Models.Description;
using Assets.Core.Models.SerializableModels;
using Client.Models.References;

namespace Assets.Core.Models.ResourceObjects
{
    public class ResourceObjectContext : IIndexedCollectionContext
    {
        private readonly Descriptions<ResourceObjectDescription> _descriptions;

        // PORTED_RVA: 0x5c40fa4
        public Descriptions<ResourceObjectDescription> Descriptions => _descriptions;

        // PORTED_RVA: 0x5c40f6c
        public ResourceObjectContext(References references)
        {
            _descriptions = references.ResourceObjects;
        }
    }
}
