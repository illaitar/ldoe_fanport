// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.AddPetRewardResult
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult
{
    public class AddPetRewardResult : RewardResult
    {
        private readonly PetInventoryStack _stack;

        // PORTED_RVA: 0x473af38
        public PetInventoryStack Stack => _stack;

        // PORTED_RVA: 0x473ad88
        public AddPetRewardResult(string type, PetInventoryStack stack)
            : base(type)
        {
            _stack = stack;
        }
    }
}
