// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.StatMaxAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class StatMaxAmount : Amount
    {
        private readonly string _stat;

        public string Stat
        {
            // PORTED_RVA: 0x47e7c98
            get => _stat;
        }

        // PORTED_RVA: 0x47e7c08
        public StatMaxAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _stat = descrNode.GetString("stat", string.Empty);
        }

        // PORTED_RVA: 0x47e7ca0
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            if (GetResource(entity, arguments) is IMaximizedResource maximized)
            {
                return maximized.Maximum;
            }
            return 0.0;
        }

        // PORTED_RVA: 0x47e7d6c
        public IResource GetResource(IEntity entity, IArguments arguments = null)
        {
            return entity.Get<IResourceCollection>("stats")[_stat];
        }
    }
}
