// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.AddPetReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class AddPetReward : Reward
    {
        private readonly string _stack;
        private readonly int _gender;
        private readonly int _rank;

        // PORTED_RVA: 0x46d3420
        public AddPetReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _stack = descrNode.GetString("stack", "");
            _gender = descrNode.GetInt("gender");
            _rank = descrNode.GetInt("rank");
        }

        // PORTED_RVA: 0x46d3514
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            Player player = (Player)entity;
            PetWorkbench workbench = (PetWorkbench)arguments.GetEntity("workbench");
            PetInventoryStack stack = workbench.AddPet(player, _stack, _gender, _rank);
            return new AddPetRewardResult(Type, stack);
        }
    }
}
