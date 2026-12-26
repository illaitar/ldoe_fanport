// PORTED_CLASS: Framework.Legacy.Core.References.References
using System.Collections.Generic;
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.DescriptionContext;
using Framework.Legacy.Core.Factories;

namespace Framework.Legacy.Core.References
{
    public abstract class References : IReferences
    {
        protected readonly IDescriptionContext _context;
        private readonly IDictionary<string, object> _items = new Dictionary<string, object>();

        // PORTED_RVA: 0x88e4744
        public string Version { get; }

        // PORTED_RVA: 0x88e461c
        protected References(IFactories factories, string version)
        {
            _context = new DescriptionContext.DescriptionContext(factories, this);
            Version = version;
        }

        // PORTED_RVA: 0x680ea3c
        public Collection.IReadOnlyCollection<T> Get<T>(string key) where T : class
        {
            return (Collection.IReadOnlyCollection<T>)_items[key];
        }

        // PORTED_RVA: 0x680e978
        protected Collection.IReadOnlyCollection<T> AddReference<T>(string id, Collection.IReadOnlyCollection<T> reference) where T : class
        {
            _items.Add(id, reference);
            return reference;
        }
    }
}
