// PORTED_CLASS: Models.References.BaseReferences
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Core.Factories;
using Framework.Legacy.Core.Value;

namespace Models.References
{
    public abstract class BaseReferences : Framework.Legacy.Core.References.References
    {
        // PORTED_RVA: 0x8af9f30
        protected BaseReferences(IFactories factories, string version)
            : base(factories, version)
        {
        }

        // PORTED_RVA: 0x65b0258
        // PORTED_RVA: 0x65b0060
        protected IReadOnlyCollection<T> AddReference<T>(string name, IValue referencesValue) where T : class
        {
            return AddReference<T>(name, new DictionaryLazyDescriptions<T>((string key, IValue value) => _context.Factories.Get<T, IDescriptionReader>().Build(new DescriptionReader(_context, value, key)), referencesValue[name]));
        }
    }
}
