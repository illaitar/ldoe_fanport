// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ChildPetColorReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ChildPetColorReward : WorkbenchInventoryStackReward
    {
        private readonly string _color;

        // PORTED_RVA: 0x46d9664
        public ChildPetColorReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _color = descrNode.GetString("color", "");
        }

        // PORTED_RVA: 0x46d96f4
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            GetInventoryStack<ChildPetInventoryStack>(arguments).AddParentColor(_color);
            return new EmptyRewardResult(Type);
        }
    }
}
