// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.WeaponAttackLocationActionDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class WeaponAttackLocationActionDescription : LocationActionDescriptionBase
    {
        private readonly HashSet<string> _resourceFilter;
        private readonly bool _filterInclude;
        private readonly DoublePrivate _overrideAttackDamageTime;
        private readonly DoublePrivate _overrideAttackEndingTime;

        public bool DestroyResourceObjects
        {
            // PORTED_RVA: 0x45e7550
            get;
        }

        public bool DamageBuildings
        {
            // PORTED_RVA: 0x45e7558
            get;
        }

        public bool UseMercenaryFormula
        {
            // PORTED_RVA: 0x45e7560
            get;
        }

        public IRequirement MinDamageRequirement
        {
            // PORTED_RVA: 0x45e7568
            get;
        }

        public double OverrideAttackDamageTime
        {
            // PORTED_RVA: 0x45e7570
            get => _overrideAttackDamageTime.GetValue();
        }

        public double OverrideAttackEndingTime
        {
            // PORTED_RVA: 0x45e7588
            get => _overrideAttackEndingTime.GetValue();
        }

        public string OverrideWeaponId
        {
            // PORTED_RVA: 0x45e75a0
            get;
        }

        public bool CheckWalls
        {
            // PORTED_RVA: 0x45e75a8
            get;
        }

        // PORTED_RVA: 0x45e6340
        public WeaponAttackLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            DestroyResourceObjects = descrNode.GetBool("destroy_resource_objects");
            DamageBuildings = descrNode.GetBool("damage_buildings");
            UseMercenaryFormula = descrNode.GetBool("use_mercenary_formula");
            MinDamageRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("min_damage_requirement"));
            OverrideWeaponId = descrNode.GetString("override_weapon_id");
            _resourceFilter = descrNode.GetHashSetString("resource_filter");
            _filterInclude = descrNode.GetBool("filter_include", true);
            CheckWalls = descrNode.GetBool("check_walls", true);
            _overrideAttackDamageTime = new DoublePrivate((double)descrNode.GetFloat("override_attack_damage_time", -1f));
            _overrideAttackEndingTime = new DoublePrivate((double)descrNode.GetFloat("override_attack_ending_time", -1f));
        }

        // PORTED_RVA: 0x45e75b0
        public bool CheckResource(string resourceId)
        {
            if (_resourceFilter.Count == 0)
            {
                return true;
            }
            return _resourceFilter.Contains(resourceId) == _filterInclude;
        }
    }
}
