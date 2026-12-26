// PORTED_CLASS: Models.EntityDescription.EmptyEntityDescription
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Ecs.Strategy;

namespace Models.EntityDescription
{
    public class EmptyEntityDescription : global::Framework.Legacy.Ecs.Entity.EntityDescription
    {
        // PORTED_RVA: 0x8c163b8
        public static readonly EmptyEntityDescription Instance = new EmptyEntityDescription("empty", "empty");

        // PORTED_RVA: 0x8c1605c
        public EmptyEntityDescription(IDescriptionReader reader)
            : base(reader.Id, reader.GetNode("type").AsString(), reader.GetNode("replication").Build<IStrategy>())
        {
        }

        // PORTED_RVA: 0x8c1630c
        public EmptyEntityDescription(string id, string type)
            : base(id, type, AllKeysStrategy.Instance)
        {
        }
    }
}
