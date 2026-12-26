// PORTED_CLASS: Assets.Assets.Core.Models.LocationActions.Views.ViewDescriptions.MultipleProjectilesLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Extensions;

namespace Assets.Assets.Core.Models.LocationActions.Views.ViewDescriptions
{
    public class MultipleProjectilesLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        public string PoolItemId
        {
            // PORTED_RVA: 0x53e0eb8
            get;
        }

        public string ThrowSound
        {
            // PORTED_RVA: 0x53e0ec0
            get;
        }

        public string CollisionSound
        {
            // PORTED_RVA: 0x53e0ec8
            get;
        }

        // PORTED_RVA: 0x53e0ed0
        public MultipleProjectilesLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            PoolItemId = descrNode.GetString("pool_item_id", "");
            ThrowSound = descrNode.GetString("throw_sound", "");
            CollisionSound = descrNode.GetString("collision_sound", "");
        }
    }
}
