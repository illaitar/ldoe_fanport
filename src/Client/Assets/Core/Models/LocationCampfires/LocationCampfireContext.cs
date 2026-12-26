// PORTED_CLASS: Assets.Core.Models.LocationCampfires.LocationCampfireContext
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.SerializableModels;

namespace Assets.Core.Models.LocationCampfires
{
    public class LocationCampfireContext : IIndexedCollectionContext
    {
        private readonly EntityContext _context;

        public Descriptions<LocationCampfireDescription> Descriptions { get; private set; }

        // PORTED_RVA: 0x5cec498
        public EntityContext Context => _context;

        // PORTED_RVA: 0x5cec440
        public LocationCampfireContext(EntityContext context)
        {
            _context = context;
            Descriptions = _context.References.LocationCampfires;
        }
    }
}
