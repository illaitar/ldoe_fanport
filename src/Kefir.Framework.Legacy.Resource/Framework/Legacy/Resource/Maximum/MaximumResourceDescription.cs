// PORTED_CLASS: Framework.Legacy.Resource.Maximum.MaximumResourceDescription
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Typed;
using Framework.Legacy.Ecs.Resource;

namespace Framework.Legacy.Resource.Maximum
{
    public abstract class MaximumResourceDescription : ResourceDescription, IMaximumResourceDescription, IResourceDescription, ITyped, IIdentified
    {
        private readonly long _maximum;

        // PORTED_RVA: 0x8905618
        protected MaximumResourceDescription(string id, string type, long maximum)
            : base(id, type)
        {
            _maximum = maximum;
        }

        // PORTED_RVA: 0x8905650
        public long Maximum => _maximum;
    }
}
