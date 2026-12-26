// PORTED_CLASS: Models.Requirements.SyncRequirement
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Core.Typed;
using Models.Rewards;

namespace Models.Requirements
{
    public abstract class SyncRequirement : Typed, ISyncRequirement
    {
        // PORTED_RVA: 0x8af6cf0
        protected SyncRequirement(IDescriptionReader reader)
            : base(reader.Id, reader.TryGetNode("type").AsString(""))
        {
        }

        // PORTED_RVA: 0x8af7568
        protected SyncRequirement(string type)
            : base(string.Empty, type)
        {
        }

        public abstract bool Check(IEntityContext context);
    }
}
