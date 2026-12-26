// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CreateKittenBoxReward
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class CreateKittenBoxReward : Reward
    {
        private readonly string _stack;
        private readonly string _generationData;
        private readonly IAmount _amount;

        // PORTED_RVA: 0x46e11f0
        public string StackId => _stack;

        // PORTED_RVA: 0x46e11f8
        public string GenerationDataKey => _generationData;

        // PORTED_RVA: 0x46e1200
        public IAmount Amount => _amount;

        // PORTED_RVA: 0x46e1208
        public CreateKittenBoxReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _stack = descrNode.GetString("stack", "");
            _generationData = descrNode.GetString("generation_data", "");
            _amount = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("amount", 1));
        }

        // PORTED_RVA: 0x46e1404
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            KittenBoxInventoryStackDescription description = entity.Context.References.InventoryStacks.Get<KittenBoxInventoryStackDescription>(_stack);
            string generationData = string.IsNullOrEmpty(_generationData) ? description.GenerationDataKey : _generationData;
            IInventories inventories = entity.Context.Player.Character.Get<IInventories>("inventories");
            int amount = (int)_amount.Generate(entity, arguments);
            for (int i = 0; i < amount; i++)
            {
                KittenBoxInventoryStack stack = new KittenBoxInventoryStack(_stack, description, EmptyRaw.Default);
                stack.SetGenerationDataKey(generationData);
                inventories.Add(stack);
                entity.Context.AnalyticsManager.SendGetKittenBox(stack.Id + "_" + generationData, "create_kitten_box_reward", amount);
            }
            return new EmptyRewardResult(Type);
        }
    }
}
