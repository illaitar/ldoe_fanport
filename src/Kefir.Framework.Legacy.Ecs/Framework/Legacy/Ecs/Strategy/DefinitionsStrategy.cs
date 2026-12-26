// PORTED_CLASS: Framework.Legacy.Ecs.Strategy.DefinitionsStrategy
using System.Collections.Generic;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Ecs.Strategy.Custom;

namespace Framework.Legacy.Ecs.Strategy
{
    public class DefinitionsStrategy : Strategy
    {
        private readonly Dictionary<Definition, IStrategy> _definitions;

        // PORTED_RVA: 0x88f6770
        public DefinitionsStrategy(Dictionary<Definition, IStrategy> definitions, IStrategy defaultStrategy = null)
        {
            _definitions = definitions.FillRemainingDefinitions(defaultStrategy ?? AllKeysStrategy.Instance);
        }

        // PORTED_RVA: 0x88f6bec
        public override bool Contains(string key, IReplicationSettings settings)
        {
            return _definitions[DefinitionExtensions.FromString(settings.Group)].Contains(key, settings);
        }
    }
}
