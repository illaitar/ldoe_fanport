// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ChildPetArgumentColorReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ChildPetArgumentColorReward : WorkbenchInventoryStackReward
    {
        private readonly string _colorArgument;

        // PORTED_RVA: 0x46d9488
        public ChildPetArgumentColorReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _colorArgument = descrNode.GetString("color_argument", "");
        }

        // PORTED_RVA: 0x46d9518
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            string color = arguments.GetString(_colorArgument, "");
            GetInventoryStack<ChildPetInventoryStack>(arguments).AddParentColor(color);
            return new EmptyRewardResult(Type);
        }
    }
}
