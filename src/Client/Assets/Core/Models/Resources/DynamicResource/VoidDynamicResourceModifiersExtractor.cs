// PORTED_CLASS: Assets.Core.Models.Resources.DynamicResource.VoidDynamicResourceModifiersExtractor
using System.Collections.Generic;
using System.Linq;

namespace Assets.Core.Models.Resources.DynamicResource
{
    public sealed class VoidDynamicResourceModifiersExtractor : IDynamicResourceModifiersExtractor
    {
        // PORTED_RVA: 0x5c3d1f0
        public static IDynamicResourceModifiersExtractor Instance { get; } = new VoidDynamicResourceModifiersExtractor();

        // PORTED_RVA: 0x5c3d248
        private VoidDynamicResourceModifiersExtractor()
        {
        }

        // PORTED_RVA: 0x5c3d250
        public IEnumerable<DynamicResourceModifier> Extract(string dynamicResourceId)
        {
            return Enumerable.Empty<DynamicResourceModifier>();
        }
    }
}
