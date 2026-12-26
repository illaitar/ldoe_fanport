// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.SyncResourceTotalRewardAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;
using Framework.Legacy.Ecs.Resource;
using Models.Resources;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class SyncResourceTotalRewardAmount : Amount
    {
        public string Resource
        {
            // PORTED_RVA: 0x47eb6c0
            get;
        }

        // PORTED_RVA: 0x47eb6c8
        public SyncResourceTotalRewardAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Resource = descrNode.GetString("resource", string.Empty);
        }

        // PORTED_RVA: 0x47eb758
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            (bool found, ConsumableRewardResource resource) = GetServerConsumableRewardResource(entity);
            return found ? resource.GetResourceState().Item1 : 0.0;
        }

        // PORTED_RVA: 0x47eb788
        private (bool, ConsumableRewardResource) GetServerConsumableRewardResource(IEntity entity)
        {
            if (entity.Context.SyncModels.UserModel.Resources.TryGetValue(Resource, out IResource res)
                && res is ConsumableRewardResource consumable)
            {
                return (true, consumable);
            }
            return (false, null);
        }
    }
}
