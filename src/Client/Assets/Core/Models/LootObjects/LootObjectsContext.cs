// PORTED_CLASS: Assets.Core.Models.LootObjects.LootObjectsContext
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.SerializableModels;

namespace Assets.Core.Models.LootObjects
{
    public class LootObjectsContext : IIndexedCollectionContext
    {
        public Descriptions<LootObjectDescription> Descriptions { get; }
        public EntityContext Context { get; }

        // PORTED_RVA: 0x5cd1c70
        public LootObjectsContext(EntityContext context)
        {
            Context = context;
            Descriptions = Context.References.LootObjects;
        }
    }
}
