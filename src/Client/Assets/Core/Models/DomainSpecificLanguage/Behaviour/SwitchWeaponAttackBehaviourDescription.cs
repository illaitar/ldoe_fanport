// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.SwitchWeaponAttackBehaviourDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public abstract class SwitchWeaponAttackBehaviourDescription : AttackBehaviourDescription
    {
        protected readonly Dictionary<string, float> _weapons = new Dictionary<string, float>();
        protected readonly float _totalWeightSum;

        // PORTED_RVA: 0x467d824
        public Dictionary<string, float> Weapons
        {
            get { return _weapons; }
        }

        // PORTED_RVA: 0x467d82c
        public float TotalWeightSum
        {
            get { return _totalWeightSum; }
        }

        // PORTED_RVA: 0x467d41c
        protected SwitchWeaponAttackBehaviourDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IDictionary<string, object> weaponsNode = descrNode.GetNode("weapons");
            float sum = 0f;
            foreach (string key in weaponsNode.Keys)
            {
                float weight = weaponsNode.GetFloat(key, 0f);
                sum += weight;
                _weapons.Add(key, weight);
            }
            _totalWeightSum = sum;
        }
    }
}
