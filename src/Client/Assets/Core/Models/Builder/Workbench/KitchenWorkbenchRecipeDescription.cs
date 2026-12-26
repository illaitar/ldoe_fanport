// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.KitchenWorkbenchRecipeDescription
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Randoms;
using Extensions;
using Framework.Legacy.Core.Either;
using Models.Unit;

namespace Assets.Core.Models.Builder.Workbench
{
    public class KitchenWorkbenchRecipeDescription : WorkbenchRecipeDescription
    {
        public IAmount SuccessChance { get; }
        public string ParentRecipeId { get; }
        public string UnlockTip { get; }
        public string UnlockStackId { get; }

        // PORTED_RVA: 0x5e8b42c
        public KitchenWorkbenchRecipeDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ParentRecipeId = descrNode.GetString("parent_recipe");
            UnlockTip = descrNode.GetString("unlock_tip");
            UnlockStackId = descrNode.GetString("unlock_stack");
            SuccessChance = BuildTypedDescription<IAmount>(descrNode.GetValue("success_chance", (object)0));
        }

        // PORTED_RVA: 0x5e8b630
        public override void AwardRecipe(IWorkbench workbench, IEntity player, IArguments arguments)
        {
            _reward.Award(workbench, arguments);
            KitchenWorkbench kitchenWorkbench = (KitchenWorkbench)workbench;
            if (!CheckSuccess(kitchenWorkbench, player, arguments))
            {
                kitchenWorkbench.OutputInventories.Add(GetFailRewardStack(kitchenWorkbench, player));
                return;
            }
            IEither<Unit, IInventoryStack> result = GetRecipeRewardStack(player.Context.References);
            if (result.IsRight)
            {
                kitchenWorkbench.OutputInventories.Add(result.AsRight);
            }
        }

        // PORTED_RVA: 0x5e8c09c
        private IInventoryStack GetFailRewardStack(KitchenWorkbench kitchenWorkbench, IEntity player)
        {
            string stackId = kitchenWorkbench.Description.FailRewardStack;
            if (string.IsNullOrEmpty(stackId))
            {
                return null;
            }
            InventoryStackDescription description = player.Context.References.InventoryStacks[stackId];
            IInventoryStack stack = FactoryManager.Factory.Build<IInventoryStack>(description.Type, stackId, description, new Dictionary<string, object>());
            stack.ChangeAmount(1);
            return stack;
        }

        // PORTED_RVA: 0x5e8bab4
        private bool CheckSuccess(KitchenWorkbench kitchenWorkbench, IEntity player, IArguments arguments)
        {
            string spiceStackId = kitchenWorkbench.SpiceStackId;
            int roll = player.Context.Player.RandomModels[kitchenWorkbench.Description.RandomModelId].FromRange(0, 99, true);
            double chance = SuccessChance.Generate(player, arguments);
            if (!string.IsNullOrEmpty(spiceStackId))
            {
                foreach ((string _, IAmount additionalChance, bool _) in kitchenWorkbench.Description.CookingSpices.Where(spiceData => spiceData.Item1 == spiceStackId))
                {
                    chance += additionalChance.Generate(player, arguments);
                    break;
                }
            }
            return roll < chance;
        }
    }
}
