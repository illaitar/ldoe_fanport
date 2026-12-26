// PORTED_CLASS: Assets.Core.Models.Resources.DynamicResource.EffectDynamicResourceModifiersExtractor
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Effect;

namespace Assets.Core.Models.Resources.DynamicResource
{
    public sealed class EffectDynamicResourceModifiersExtractor : IDynamicResourceModifiersExtractor
    {
        private readonly CharacterModel _characterModel;

        // PORTED_RVA: 0x5c3a104
        public EffectDynamicResourceModifiersExtractor(CharacterModel characterModel)
        {
            _characterModel = characterModel;
        }

        // PORTED_RVA: 0x5c3a134
        public IEnumerable<DynamicResourceModifier> Extract(string dynamicResourceId)
        {
            foreach (IEffect effect in _characterModel.Effects)
            {
                if (effect.Description is DynamicResourceEffectDescription dynamicDesc
                    && dynamicDesc.DynamicResource == dynamicResourceId)
                {
                    yield return dynamicDesc.DynamicResourceModifier;
                }

                if (effect is StackingEffect stackingEffect)
                {
                    foreach (StackModifierEntry entry in stackingEffect.GetCurrentStatModifiers())
                    {
                        if (entry.ResourceId == dynamicResourceId)
                        {
                            yield return entry.Modifier;
                        }
                    }
                }
            }
        }
    }
}
