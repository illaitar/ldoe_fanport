// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.SyncUserLongAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;
using Models.Model.Long;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class SyncUserLongAmount : Amount
    {
        private readonly string _key;

        // PORTED_RVA: 0x47eba40
        public SyncUserLongAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _key = descrNode.GetString("key", string.Empty);
        }

        // PORTED_RVA: 0x47ebad0
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return ((Player)entity).Context.SyncModels.UserUpdater.Entity.Get<ILong>(_key).Value;
        }
    }
}
