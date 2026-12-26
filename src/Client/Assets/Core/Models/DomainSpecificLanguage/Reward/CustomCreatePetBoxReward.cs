// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CustomCreatePetBoxReward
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
    public class CustomCreatePetBoxReward : Reward
    {
        private readonly string _stack;
        private readonly string _color;
        private readonly int _gender;
        private readonly int _rank;
        private readonly int _maxRank;

        // PORTED_RVA: 0x46e2d40
        public CustomCreatePetBoxReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _stack = descrNode.GetString("stack", "");
            _color = descrNode.GetString("color", "");
            _gender = descrNode.GetInt("gender");
            _rank = descrNode.GetInt("rank");
            _maxRank = descrNode.GetInt("max_rank");
        }

        // PORTED_RVA: 0x46e2ea0
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            PetBoxInventoryStackDescription description = References.Instance.InventoryStacks.Get<PetBoxInventoryStackDescription>(_stack);
            PetBoxInventoryStack stack = new PetBoxInventoryStack(_stack, description, new Dictionary<string, object>());
            stack.SetColor(_color);
            stack.SetGender(_gender);
            stack.SetRank(_rank);
            stack.SetMaxRank(_maxRank);
            entity.Get<IInventories>("inventories").Add(stack);
            return new EmptyRewardResult(Type);
        }
    }
}
