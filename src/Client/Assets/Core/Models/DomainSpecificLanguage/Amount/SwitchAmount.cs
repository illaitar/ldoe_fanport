// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.SwitchAmount
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class SwitchAmount : Amount
    {
        public List<RequirementAmountWrapper> Cases
        {
            // PORTED_RVA: 0x47e9524
            get;
        }

        public RequirementAmountWrapper Default
        {
            // PORTED_RVA: 0x47e952c
            get;
        }

        // PORTED_RVA: 0x47e9534
        public SwitchAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Cases = descrNode.GetNodeList("cases").Select(raw => new RequirementAmountWrapper(raw)).ToList();
            Default = new RequirementAmountWrapper(descrNode.TryGetNode("default"));
        }

        // PORTED_RVA: 0x47e9718
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            for (int i = 0; i < Cases.Count; i++)
            {
                if (Cases[i].Requirement.Check(entity, arguments))
                {
                    return Cases[i].Amount.Generate(entity, arguments);
                }
            }
            return Default.Amount.Generate(entity, arguments);
        }
    }
}
