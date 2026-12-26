// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.DefaultCutsceneResponseDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Core.Models.Typed;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public sealed class DefaultCutsceneResponseDescription : TypedDescription, ICutsceneResponseDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x4669c2c
        public DefaultCutsceneResponseDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
        }

        // PORTED_RVA: 0x4669c50
        public void Do(CharacterModel character)
        {
        }

        // PORTED_RVA: 0x4669c54
        public void Undo(CharacterModel character)
        {
        }
    }
}
