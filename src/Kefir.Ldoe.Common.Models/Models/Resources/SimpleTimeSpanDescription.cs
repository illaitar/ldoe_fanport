// PORTED_CLASS: Models.Resources.SimpleTimeSpanDescription
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Typed;

namespace Models.Resources
{
    public sealed class SimpleTimeSpanDescription : Typed, ITimeSpanDescription, ITyped, IIdentified
    {
        // PORTED_RVA: 0x8af6094
        public long BeginTs { get; }

        // PORTED_RVA: 0x8af609c
        public long Period { get; }

        // PORTED_RVA: 0x8ae8f08
        public SimpleTimeSpanDescription(IDescriptionReader reader)
            : base(reader.Id, reader.GetNode("type").AsString())
        {
            BeginTs = reader.GetNode("begin_ts").AsLong();
            Period = reader.GetNode("period").AsLong();
        }
    }
}
