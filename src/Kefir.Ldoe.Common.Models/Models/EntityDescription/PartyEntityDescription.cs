// PORTED_CLASS: Models.EntityDescription.PartyEntityDescription
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Typed;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Strategy;

namespace Models.EntityDescription
{
    public class PartyEntityDescription : IEntityDescription, ITyped, IIdentified
    {
        // PORTED_RVA: 0x8c16438
        public string Id { get; }

        // PORTED_RVA: 0x8c16440
        public string Type { get; }

        // PORTED_RVA: 0x8c16448
        public IStrategy Replication { get; }

        // PORTED_RVA: 0x8c16450
        public PartyEntityDescription(IDescriptionReader reader)
        {
            Id = reader.Id;
            Type = reader.GetNode("type").AsString();
            Replication = AllKeysStrategy.Instance;
        }
    }
}
