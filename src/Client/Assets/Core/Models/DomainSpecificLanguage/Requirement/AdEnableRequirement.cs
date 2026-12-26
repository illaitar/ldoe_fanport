// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.AdEnableRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class AdEnableRequirement : Requirement
    {
        private readonly string _adUnit;

        // PORTED_RVA: 0x474ce00
        public AdEnableRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _adUnit = descrNode.GetString("ad_unit", "");
        }

        // PORTED_RVA: 0x474ceb4
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return entity.Context.ModelView.AdsModelView.CheckAvailable(entity.Context, _adUnit);
        }
    }
}
