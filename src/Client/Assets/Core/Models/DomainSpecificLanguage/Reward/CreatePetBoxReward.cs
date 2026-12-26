// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CreatePetBoxReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class CreatePetBoxReward : Reward
    {
        private readonly string _stack;
        private readonly string _inventory;

        // PORTED_RVA: 0x46e24d8
        public CreatePetBoxReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _stack = descrNode.GetString("stack", "");
            _inventory = descrNode.GetString("inventory", "inventories");
        }

        // PORTED_RVA: 0x46e25bc
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            PetBoxInventoryStackDescription description = References.Instance.InventoryStacks.Get<PetBoxInventoryStackDescription>(_stack);
            PetBoxInventoryStack stack = new PetBoxInventoryStack(_stack, description, new Dictionary<string, object>());
            stack.SetColor(arguments.GetString("color", ""));
            stack.SetGender((int)arguments.GetDouble("gender"));
            stack.SetRank((int)arguments.GetDouble("rank"));
            stack.SetMaxRank((int)arguments.GetDouble("max_rank"));
            entity.Get<IInventories>(_inventory).Add(stack);
            return new EmptyRewardResult(Type);
        }
    }
}
