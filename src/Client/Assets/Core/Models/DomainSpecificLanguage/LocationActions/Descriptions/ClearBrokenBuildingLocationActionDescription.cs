// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ClearBrokenBuildingLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class ClearBrokenBuildingLocationActionDescription : LocationActionDescriptionBase
    {
        public bool IsRemoveWalls
        {
            // PORTED_RVA: 0x45d9d78
            get;
        }

        public bool IsRemoveFoundaments
        {
            // PORTED_RVA: 0x45d9d80
            get;
        }

        public bool IsRemoveFurniture
        {
            // PORTED_RVA: 0x45d9d88
            get;
        }

        // PORTED_RVA: 0x45d9d90
        public ClearBrokenBuildingLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IsRemoveWalls = descrNode.GetBool("is_remove_walls", true);
            IsRemoveFoundaments = descrNode.GetBool("is_remove_foundametns", true);
            IsRemoveFurniture = descrNode.GetBool("is_remove_furniture", true);
        }
    }
}
