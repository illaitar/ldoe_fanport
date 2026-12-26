// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.SyncResourceAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;
using Framework.Legacy.Ecs.Resource;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class SyncResourceAmount : Amount
    {
        public string Resource
        {
            // PORTED_RVA: 0x47eafd8
            get;
        }

        // PORTED_RVA: 0x47eafe0
        public SyncResourceAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Resource = descrNode.GetString("resource", string.Empty);
        }

        // PORTED_RVA: 0x47eb070
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return GetResource(entity).Amount;
        }

        // PORTED_RVA: 0x47eb12c
        public IResource GetResource(IEntity entity)
        {
            return entity.Context.SyncModels.UserModel.Resources.Get<IResource>(Resource);
        }
    }
}
