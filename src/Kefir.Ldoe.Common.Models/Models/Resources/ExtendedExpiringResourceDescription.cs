// PORTED_CLASS: Models.Resources.ExtendedExpiringResourceDescription
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Typed;
using Framework.Legacy.Ecs.Resource;
using Framework.Legacy.Resource.Expiring;
using Framework.Legacy.Resource.Maximum;

namespace Models.Resources
{
    public sealed class ExtendedExpiringResourceDescription : Typed, IExpiringResourceDescription, IMaximumResourceDescription, IResourceDescription, ITyped, IIdentified
    {
        // PORTED_RVA: 0x8af5128
        public long Maximum { get; }

        // PORTED_RVA: 0x8af5130
        public long Begin { get; }

        // PORTED_RVA: 0x8af5138
        public long Period { get; }

        // PORTED_RVA: 0x8ada810
        public ExtendedExpiringResourceDescription(IDescriptionReader reader)
            : base(reader.Id, reader.GetNode("type").AsString())
        {
            Maximum = reader.GetNode("maximum").AsLong();
            ITimeSpanDescription timeSpan = reader.GetNode("timespan").Build<ITimeSpanDescription>();
            Begin = timeSpan.BeginTs;
            Period = timeSpan.Period;
        }
    }
}
