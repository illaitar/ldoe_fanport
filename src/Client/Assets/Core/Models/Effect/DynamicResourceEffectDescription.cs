// PORTED_CLASS: Assets.Core.Models.Effect.DynamicResourceEffectDescription
using System.Collections.Generic;
using Assets.Core.Models.Resources.DynamicResource;
using Extensions;

namespace Assets.Core.Models.Effect
{
    public class DynamicResourceEffectDescription : TickEffectDescription
    {
        private readonly DynamicResourceModifierDescription _dynamicResourceModifier;

        // PORTED_RVA: 0x5defae0
        public string DynamicResource => _dynamicResourceModifier.Resource;

        // PORTED_RVA: 0x5defaf8
        public DynamicResourceModifier DynamicResourceModifier => new DynamicResourceModifier(
            _dynamicResourceModifier.ModifierType,
            _dynamicResourceModifier.ModifierAmount,
            _dynamicResourceModifier.HiddenInUi);

        // PORTED_RVA: 0x5defc70
        public DynamicResourceEffectDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _dynamicResourceModifier = new DynamicResourceModifierDescription(descrNode.TryGetNode("modified_dynamic_resource"));
        }
    }
}
