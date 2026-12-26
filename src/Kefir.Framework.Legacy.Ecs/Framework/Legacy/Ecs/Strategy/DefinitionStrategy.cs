// PORTED_CLASS: Framework.Legacy.Ecs.Strategy.DefinitionStrategy
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.ReplicationSettings;

namespace Framework.Legacy.Ecs.Strategy
{
    public class DefinitionStrategy : Strategy
    {
        private readonly IDictionaryCollection<IStrategy> _definitions;

        // PORTED_RVA: 0x88f57b8
        public DefinitionStrategy(IDictionaryCollection<IStrategy> definitions)
        {
            _definitions = definitions;
        }

        // PORTED_RVA: 0x88f65c8
        public override bool Contains(string key, IReplicationSettings settings)
        {
            return _definitions[settings.Group].Contains(key, settings);
        }
    }
}
