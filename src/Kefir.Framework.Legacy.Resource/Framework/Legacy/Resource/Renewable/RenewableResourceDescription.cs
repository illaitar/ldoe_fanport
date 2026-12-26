// PORTED_CLASS: Framework.Legacy.Resource.Renewable.RenewableResourceDescription
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Typed;
using Framework.Legacy.Ecs.Resource;
using Framework.Legacy.Resource.Maximum;

namespace Framework.Legacy.Resource.Renewable
{
    public class RenewableResourceDescription : MaximumResourceDescription, IRenewableResourceDescription, IMaximumResourceDescription, IResourceDescription, ITyped, IIdentified
    {
        private readonly long _recoveryTime;
        private readonly long _recoveryStep;

        // PORTED_RVA: 0x8904200
        public RenewableResourceDescription(string id, string type, long recoveryTime, long recoveryStep, long maximum)
            : base(id, type, maximum)
        {
            _recoveryTime = recoveryTime;
            _recoveryStep = recoveryStep;
        }

        // PORTED_RVA: 0x8905640
        public long RecoveryTime => _recoveryTime;

        // PORTED_RVA: 0x8905648
        public long RecoveryStep => _recoveryStep;
    }
}
