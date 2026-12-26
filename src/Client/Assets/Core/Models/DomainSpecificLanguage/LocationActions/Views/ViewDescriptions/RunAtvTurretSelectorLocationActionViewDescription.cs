// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.RunAtvTurretSelectorLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    internal class RunAtvTurretSelectorLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466d1e8
        public string StackId { get; }

        // PORTED_RVA: 0x466d1f0
        public string PrefabName { get; }

        // PORTED_RVA: 0x466d1f8
        public RunAtvTurretSelectorLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            StackId = descrNode.GetString("stack_id", string.Empty);
            PrefabName = descrNode.GetString("prefab_name", string.Empty);
        }
    }
}
