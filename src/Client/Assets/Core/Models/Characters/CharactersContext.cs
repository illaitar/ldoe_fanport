// PORTED_CLASS: Assets.Core.Models.Characters.CharactersContext
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.Entity;
using Assets.Core.Models.SerializableModels;

namespace Assets.Core.Models.Characters
{
    public class CharactersContext : IIndexedCollectionContext
    {
        private readonly EntityContext _entityContext;

        // PORTED_RVA: 0x5e4c350
        public EntityContext EntityContext => _entityContext;

        // PORTED_RVA: 0x5e4aafc
        public CharactersContext(EntityContext entityContext)
        {
            _entityContext = entityContext;
        }
    }
}
