// PORTED_CLASS: Framework.Legacy.Resource.Expiring.ExpiringResourceDescription
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Typed;
using Framework.Legacy.Ecs.Resource;
using Framework.Legacy.Resource.Maximum;

namespace Framework.Legacy.Resource.Expiring
{
    public class ExpiringResourceDescription : MaximumResourceDescription, IExpiringResourceDescription, IMaximumResourceDescription, IResourceDescription, ITyped, IIdentified
    {
        private readonly long _begin;
        private readonly long _period;

        // PORTED_RVA: 0x89046b0
        public ExpiringResourceDescription(string id, string type, long maximum, long begin, long period)
            : base(id, type, maximum)
        {
            _begin = begin;
            _period = period;
        }

        // PORTED_RVA: 0x8905db4
        public long Begin => _begin;

        // PORTED_RVA: 0x8905dbc
        public long Period => _period;
    }
}
