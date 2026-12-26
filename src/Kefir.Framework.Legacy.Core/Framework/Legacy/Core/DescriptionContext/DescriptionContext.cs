// PORTED_CLASS: Framework.Legacy.Core.DescriptionContext.DescriptionContext
using Framework.Legacy.Core.Factories;
using Framework.Legacy.Core.References;

namespace Framework.Legacy.Core.DescriptionContext
{
    public class DescriptionContext : IDescriptionContext
    {
        // PORTED_RVA: 0x88f18c0
        public IFactories Factories { get; }

        // PORTED_RVA: 0x88f18c8
        public IReferences References { get; }

        // PORTED_RVA: 0x88e4700
        public DescriptionContext(IFactories factories, IReferences references)
        {
            Factories = factories;
            References = references;
        }
    }
}
