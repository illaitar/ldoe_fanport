// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.PetWorkbenchRecountReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class PetWorkbenchRecountReward : Reward
    {
        // PORTED_RVA: 0x4708798
        public PetWorkbenchRecountReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x470879c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            PetWorkbench workbench = entity.Get<PetWorkbench>("workbench");
            IEntity player = arguments.GetEntity("player");
            workbench.RecountConsumption(player);
            return new EmptyRewardResult(Type);
        }
    }
}
