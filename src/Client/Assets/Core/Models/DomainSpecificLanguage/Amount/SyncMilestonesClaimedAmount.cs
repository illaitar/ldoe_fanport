// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.SyncMilestonesClaimedAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;
using Framework.Legacy.Ecs.Resource;
using Models.Resources;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class SyncMilestonesClaimedAmount : Amount
    {
        private readonly string _resource;

        // PORTED_RVA: 0x47eaca4
        public SyncMilestonesClaimedAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _resource = descrNode.GetString("resource", string.Empty);
        }

        // PORTED_RVA: 0x47ead34
        public MilestonesResource GetResource(IEntity entity)
        {
            if (entity.Context.SyncModels.UserModel.Resources.TryGetValue(_resource, out IResource res)
                && res is MilestonesResource milestones)
            {
                return milestones;
            }
            return null;
        }

        // PORTED_RVA: 0x47eafb0
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            MilestonesResource resource = GetResource(entity);
            return resource != null ? resource.Claimed : 0.0;
        }
    }
}
