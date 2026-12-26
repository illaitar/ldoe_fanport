// PORTED_CLASS: Models.Entities.BattleCharacterEntityDescription
using System.Collections.Generic;
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Strategy;

namespace Models.Entities
{
    public class BattleCharacterEntityDescription : Framework.Legacy.Ecs.Entity.EntityDescription
    {
        // PORTED_RVA: 0x8c1d080
        public IEnumerable<string> ClientOtherInventoriesReplication { get; }

        // PORTED_RVA: 0x8c1ccdc
        public BattleCharacterEntityDescription(IDescriptionReader reader)
            : base(reader.Id, reader.GetNode("type").AsString(), reader.GetNode("replication").Build<IStrategy>())
        {
            ClientOtherInventoriesReplication = reader.GetNode("client_other_inventories_replication").AsStringList();
        }
    }
}
