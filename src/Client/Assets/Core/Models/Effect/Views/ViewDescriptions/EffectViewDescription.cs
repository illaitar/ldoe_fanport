// PORTED_CLASS: Assets.Core.Models.Effect.Views.ViewDescriptions.EffectViewDescription
using System.Collections.Generic;
using Assets.Core.Any.BattlerHud;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Effect.Views.ViewDescriptions
{
    public class EffectViewDescription : TypedDescription, IEffectViewDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5df8dc8
        public UiEffectDescription UiDescription { get; }

        // PORTED_RVA: 0x5df8b28
        public EffectViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            UiDescription = new UiEffectDescription(string.Empty, descrNode.TryGetNode("ui_description"));
        }
    }
}
