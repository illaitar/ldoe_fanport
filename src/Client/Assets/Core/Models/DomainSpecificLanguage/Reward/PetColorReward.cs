// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.PetColorReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class PetColorReward : WorkbenchInventoryStackReward
    {
        private readonly string _color;

        // PORTED_RVA: 0x4708644
        public PetColorReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _color = descrNode.GetString("color", "");
        }

        // PORTED_RVA: 0x47086d4
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            GetInventoryStack<PetInventoryStack>(arguments).SetColor(_color);
            return new EmptyRewardResult(Type);
        }
    }
}
