// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ObjectAttack.LocationObjectAttackActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ObjectAttack
{
    public class LocationObjectAttackActionDescription : LocationActionDescriptionBase
    {
        private readonly HashSet<string> _resourceFilter;
        private readonly bool _filterInclude;

        public string Weapon
        {
            // PORTED_RVA: 0x45e77a0
            get;
        }

        public bool IsTargetAttacks
        {
            // PORTED_RVA: 0x45e77a8
            get;
        }

        public bool DestroyResourceObjects
        {
            // PORTED_RVA: 0x45e77b0
            get;
        }

        // PORTED_RVA: 0x45e77b8
        public LocationObjectAttackActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Weapon = descrNode.GetString("weapon", string.Empty);
            IsTargetAttacks = descrNode.GetBool("is_target_attacks");
            DestroyResourceObjects = descrNode.GetBool("destroy_resource_objects");
            _resourceFilter = descrNode.GetHashSetString("resource_filter");
            _filterInclude = descrNode.GetBool("filter_include", true);
        }

        // PORTED_RVA: 0x45e7930
        public bool CheckResource(string resourceId)
        {
            if (_resourceFilter.Count == 0)
            {
                return true;
            }
            bool contains = _resourceFilter.Contains(resourceId);
            return _filterInclude ? contains : !contains;
        }
    }
}
