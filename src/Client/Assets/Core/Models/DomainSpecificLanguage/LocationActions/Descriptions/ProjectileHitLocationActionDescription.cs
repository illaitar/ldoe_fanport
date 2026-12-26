// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ProjectileHitLocationActionDescription
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class ProjectileHitLocationActionDescription : LocationActionDescriptionBase
    {
        public float Delay
        {
            // PORTED_RVA: 0x45e154c
            get;
        }

        public IAmount Damage
        {
            // PORTED_RVA: 0x45e1554
            get;
        }

        public bool UseMercenaryFormula
        {
            // PORTED_RVA: 0x45e155c
            get;
        }

        public string Weapon
        {
            // PORTED_RVA: 0x45e1564
            get;
        }

        // PORTED_RVA: 0x45e156c
        public ProjectileHitLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Delay = descrNode.GetFloat("delay");
            Damage = BuildTypedDescription<IAmount>(descrNode.GetValue("damage", 0));
            UseMercenaryFormula = descrNode.GetBool("use_mercenary_formula");
            Weapon = descrNode.GetString("weapon", string.Empty);
        }
    }
}
