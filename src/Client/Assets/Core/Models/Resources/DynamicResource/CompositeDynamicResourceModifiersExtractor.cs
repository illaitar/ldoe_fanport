// PORTED_CLASS: Assets.Core.Models.Resources.DynamicResource.CompositeDynamicResourceModifiersExtractor
using System.Collections.Generic;
using System.Linq;

namespace Assets.Core.Models.Resources.DynamicResource
{
    public sealed class CompositeDynamicResourceModifiersExtractor : IDynamicResourceModifiersExtractor
    {
        private readonly IDynamicResourceModifiersExtractor[] _extractors;

        // PORTED_RVA: 0x5c39f3c
        public CompositeDynamicResourceModifiersExtractor(params IDynamicResourceModifiersExtractor[] extractors)
        {
            _extractors = extractors;
        }

        // PORTED_RVA: 0x5c39f6c
        public IEnumerable<DynamicResourceModifier> Extract(string dynamicResourceId)
        {
            return _extractors.SelectMany(extractor => extractor.Extract(dynamicResourceId));
        }
    }
}
