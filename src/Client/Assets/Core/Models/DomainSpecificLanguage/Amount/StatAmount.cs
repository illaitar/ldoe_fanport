// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.StatAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class StatAmount : Amount
    {
        private readonly string _stat;

        public string Stat
        {
            // PORTED_RVA: 0x47e79f4
            get => _stat;
        }

        // PORTED_RVA: 0x47e7964
        public StatAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _stat = descrNode.GetString("stat", string.Empty);
        }

        // PORTED_RVA: 0x47e79fc
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return GetResource(entity, arguments).GetAmount();
        }

        // PORTED_RVA: 0x47e7ab0
        public IResource GetResource(IEntity entity, IArguments arguments = null)
        {
            return entity.Get<IResourceCollection>("stats")[_stat];
        }
    }
}
