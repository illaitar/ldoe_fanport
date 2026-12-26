// PORTED_CLASS: Assets.Core.Models.Transport.TransportModelsContext
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.SerializableModels;

namespace Assets.Core.Models.Transport
{
    public class TransportModelsContext : IIndexedCollectionContext
    {
        private readonly EntityContext _context;

        // PORTED_RVA: 0x5b8fc14
        // PORTED_RVA: 0x5b8fc1c
        public Descriptions<TransportDescription> Descriptions { get; private set; }

        // PORTED_RVA: 0x5b8fc24
        public EntityContext Context => _context;

        // PORTED_RVA: 0x5b8fbbc
        public TransportModelsContext(EntityContext context)
        {
            _context = context;
            Descriptions = _context.References.Transport;
        }
    }
}
