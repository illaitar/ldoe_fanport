// PORTED_CLASS: Models.Requirements.CheckMarkRequirement
using Framework.Legacy.Core.DescriptionReader;
using Models.Model.HybridStorageModel;
using Models.Model.Marks;
using Models.Rewards;

namespace Models.Requirements
{
    public class CheckMarkRequirement : SyncRequirement
    {
        private readonly string _markId;

        // PORTED_RVA: 0x8ad47c4
        public CheckMarkRequirement(IDescriptionReader reader)
            : base(reader)
        {
            _markId = reader.TryGetNode("mark").AsString();
        }

        // PORTED_RVA: 0x8af7344
        public override bool Check(IEntityContext context)
        {
            (_, Marks marks) = context.Entity.Get<HybridStorageModel>("hybrid_storage").GetProperty<Marks>("marks");
            return marks.HasMark(_markId);
        }
    }
}
