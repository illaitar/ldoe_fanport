// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.BoolFlagsAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class BoolFlagsAmount : Amount
    {
        private readonly List<string> _flags;

        // PORTED_RVA: 0x47c98e4
        public BoolFlagsAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _flags = descrNode.GetStringList("flags");
        }

        // PORTED_RVA: 0x47c9958
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            int count = 0;
            foreach (string flag in _flags)
            {
                if (entity.Context.Player.BoolFlags[flag].IsActive)
                {
                    count++;
                }
            }
            return count;
        }
    }
}
