// PORTED_CLASS: Assets.Core.Models.DragBoxObjects.DragBoxObjectsContext
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.SerializableModels;

namespace Assets.Core.Models.DragBoxObjects
{
    public class DragBoxObjectsContext : IIndexedCollectionContext
    {
        private readonly EntityContext _context;
        private readonly Descriptions<DragBoxObjectDescription> _descriptions;

        // PORTED_RVA: 0x5dfc680
        public Descriptions<DragBoxObjectDescription> Descriptions => _descriptions;

        // PORTED_RVA: 0x5dfc688
        public EntityContext Context => _context;

        // PORTED_RVA: 0x5dfc628
        public DragBoxObjectsContext(EntityContext context)
        {
            _context = context;
            _descriptions = _context.References.DragBoxes;
        }
    }
}
