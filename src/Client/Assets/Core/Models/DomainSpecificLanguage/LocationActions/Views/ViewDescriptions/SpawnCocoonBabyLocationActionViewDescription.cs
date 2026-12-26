// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.SpawnCocoonBabyLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class SpawnCocoonBabyLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466ddbc
        public string Prefab { get; }

        // PORTED_RVA: 0x466ddc4
        public SpawnCocoonBabyLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Prefab = descrNode.GetString("prefab", string.Empty);
        }

        // PORTED_RVA: 0x466de64
        private void DebugAddressables()
        {
        }
    }
}
