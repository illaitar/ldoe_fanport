// PORTED_CLASS: Assets.Core.Models.Resources.DynamicResource.StateDynamicResourceModifiersExtractor
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.State;

namespace Assets.Core.Models.Resources.DynamicResource
{
    public sealed class StateDynamicResourceModifiersExtractor : IDynamicResourceModifiersExtractor
    {
        private readonly CharacterModel _characterModel;

        // PORTED_RVA: 0x5c3c1cc
        public StateDynamicResourceModifiersExtractor(CharacterModel characterModel)
        {
            _characterModel = characterModel;
        }

        // PORTED_RVA: 0x5c3c1fc
        public IEnumerable<DynamicResourceModifier> Extract(string dynamicResourceId)
        {
            foreach (IState state in _characterModel.States)
            {
                if (state.Activated
                    && !string.IsNullOrEmpty(state.Description.DynamicResource)
                    && state.Description.DynamicResource == dynamicResourceId)
                {
                    yield return state.Description.DynamicResourceModifier;
                }
            }
        }
    }
}
