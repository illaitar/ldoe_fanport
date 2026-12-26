// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ProjectileDamageLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class ProjectileDamageLocationActionDescription : LocationActionDescriptionBase
    {
        public int Damage;
        // PORTED_RVA: 0x45e14d4
        public ProjectileDamageLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Damage = descrNode.GetInt("damage");
        }
    }
}
