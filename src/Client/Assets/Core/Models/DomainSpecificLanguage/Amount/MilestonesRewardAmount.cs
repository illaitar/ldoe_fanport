// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.MilestonesRewardAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;
using Framework.Legacy.Ecs.Resource;
using Models.Resources;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class MilestonesRewardAmount : Amount
    {
        private readonly string _resource;
        private readonly int _step;

        // PORTED_RVA: 0x47da42c
        public MilestonesRewardAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _resource = descrNode.GetString("resource", string.Empty);
            _step = descrNode.GetInt("step", 0);
        }

        // PORTED_RVA: 0x47da4f4
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            if (entity.Context.SyncModels.UserModel.Resources.TryGetValue(_resource, out IResource res) && res is MilestonesResource milestones)
            {
                IReadOnlyList<int> rewards = milestones.Description.Rewards;
                int index = _step - 1;
                if (index >= 0 && index < rewards.Count)
                {
                    return rewards[index];
                }
            }
            return 0.0;
        }
    }
}
