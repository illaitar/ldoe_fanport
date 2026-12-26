// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.WorkbenchRecipeDescription
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Workbench.WorkbenchSkipTimerDescription;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Client.Models.References;
using Core.Models.Typed;
using Extensions;
using Framework.Legacy.Core.Either;
using Models.Unit;

namespace Assets.Core.Models.Builder.Workbench
{
    public class WorkbenchRecipeDescription : TypedDescription, IWorkbenchRecipeDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        protected readonly List<ValueTuple<string, IntPrivate>> _price;
        protected ValueTuple<string, IntPrivate> _rewardStack;
        protected IReward _reward;
        private readonly IWorkbenchSkipTimerDescription _skipTimer;

        // PORTED_RVA: 0x5ea6da0
        public List<ValueTuple<string, IntPrivate>> Price => _price;

        // PORTED_RVA: 0x5ea6da8
        public ValueTuple<string, IntPrivate> RewardStack => _rewardStack;

        // PORTED_RVA: 0x5ea6db4
        public IWorkbenchSkipTimerDescription SkipTimer => _skipTimer;

        // PORTED_RVA: 0x5ea6dbc
        public string VisibleRequirementId { get; }

        // PORTED_RVA: 0x5ea6dc4
        public string WorkRequirementId { get; }

        // PORTED_RVA: 0x5ea6dcc
        public bool ShowItemsCount { get; }

        // PORTED_RVA: 0x5ea6dd4
        public IRequirement DrawRecipeRequirement { get; }

        // PORTED_RVA: 0x5ea6ddc
        public ILabel LockTerm { get; }

        // PORTED_RVA: 0x5ea6de4
        public ILabel LockedRecipeTerm { get; }

        // PORTED_RVA: 0x5ea6dec
        public string RecipeTag { get; }

        // PORTED_RVA: 0x5ea6df4
        public string CalendarEventId { get; }

        // PORTED_RVA: 0x5e9b178
        public WorkbenchRecipeDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IList<object> priceList = descrNode.GetObjectList("price");
            _price = new List<ValueTuple<string, IntPrivate>>();
            foreach (object obj in priceList)
            {
                IList<object> itemList = obj as IList<object>;
                _price.Add(new ValueTuple<string, IntPrivate>(
                    itemList.GetString(0, string.Empty),
                    new IntPrivate(itemList.GetInt(1, 0))));
            }

            IList<object> rewardList = descrNode.GetObjectList("reward_stack");
            _rewardStack = new ValueTuple<string, IntPrivate>(
                rewardList.GetString(0, string.Empty),
                new IntPrivate(rewardList.GetInt(1, 0)));

            _reward = BuildTypedDescription<IReward>(descrNode.TryGetNode("reward"));
            string skipTimerId = descrNode.GetString("skip_timer", string.Empty);
            _skipTimer = References.Instance.WorkbenchSkipTimers[skipTimerId];
            VisibleRequirementId = descrNode.GetString("visible_requirement", string.Empty);
            WorkRequirementId = descrNode.GetString("work_requirement", string.Empty);
            ShowItemsCount = descrNode.GetBool("show_items_count", true);

            IDictionary<string, object> drawReqNode = descrNode.TryGetNode(
                "draw_recipe_requirement",
                Consts.TrueRequirementNode);
            DrawRecipeRequirement = FactoryManager.Factory.Build<IRequirement>(
                drawReqNode.GetString("type", string.Empty),
                new object[] { drawReqNode });

            LockTerm = BuildTypedDescription<ILabel>(descrNode.GetValue<object>("lock_term"));
            LockedRecipeTerm = BuildTypedDescription<ILabel>(
                descrNode.GetValue("locked_recipe_term", "ui_recipes_tip_unknown"));
            RecipeTag = descrNode.GetString("recipe_tag", string.Empty);
            CalendarEventId = descrNode.GetString("calendar_event_id", string.Empty);
        }

        // PORTED_RVA: 0x5ea6dfc
        public bool CheckPrice(IInventory inventory)
        {
            for (int i = 0; i < _price.Count; i++)
            {
                if (!inventory.Contains(_price[i].Item1))
                {
                    return false;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x5ea6f18
        public virtual bool CheckAward(References references, IInventories inventories)
        {
            if (string.IsNullOrEmpty(_rewardStack.Item1))
            {
                return true;
            }

            IInventoryStack rewardStack = InnerGetRewardStack(
                references,
                new WorkbenchRecipeRewardStackContext(_rewardStack.Item1, _rewardStack.Item2.GetValue()));
            return inventories.StackAmountFreeSpace(rewardStack) >= rewardStack.GetAmount();
        }

        // PORTED_RVA: 0x5ea70c4
        public virtual bool CheckInput(References references, IInventoryStack inputStack)
        {
            return true;
        }

        // PORTED_RVA: 0x5ea70cc
        protected virtual IInventoryStack InnerGetRewardStack(
            References references,
            WorkbenchRecipeRewardStackContext rewardStackContext)
        {
            InventoryStackDescription descr = References.Instance.InventoryStacks[rewardStackContext.StackId];
            IInventoryStack stack = FactoryManager.Factory.Build<IInventoryStack>(
                descr.Type,
                new object[]
                {
                    rewardStackContext.StackId,
                    descr,
                    new Dictionary<string, object>(),
                });
            stack.ChangeAmount(rewardStackContext.Amount);
            return stack;
        }

        // PORTED_RVA: 0x5ea7368
        public IEither<Unit, IInventoryStack> GetRecipeRewardStack(References references)
        {
            if (string.IsNullOrEmpty(_rewardStack.Item1))
            {
                return new Left<Unit, IInventoryStack>(Unit.unit);
            }

            IInventoryStack stack = InnerGetRewardStack(
                references,
                new WorkbenchRecipeRewardStackContext(_rewardStack.Item1, _rewardStack.Item2.GetValue()));
            return new Right<Unit, IInventoryStack>(stack);
        }

        // PORTED_RVA: 0x5ea74a4
        public virtual void Make(IEntity player, IWorkbench workbench)
        {
            PayPrice(player, workbench);
            AwardRecipe(workbench, player, player.Context.Arguments);
        }

        // PORTED_RVA: 0x5ea7598
        protected virtual void PayPrice(IEntity player, IWorkbench workbench)
        {
            foreach (ValueTuple<string, IntPrivate> price in _price)
            {
                int amount = price.Item2.GetValue();
                if (workbench.InputInventories.RemoveStackAmount(price.Item1, amount))
                {
                    InventoryStackDescription descr = player.Context.References.InventoryStacks[price.Item1];
                    if (descr.Tags.Contains("transport_fuel"))
                    {
                        player.Context.AnalyticsManager.SendGasolineUseOnFurniture(workbench.Id, amount);
                    }
                }
            }
        }

        // PORTED_RVA: 0x5ea7a3c
        public virtual void AwardRecipe(IWorkbench workbench, IEntity player, IArguments arguments)
        {
            _reward.Award(workbench, arguments);
            IEither<Unit, IInventoryStack> rewardResult = GetRecipeRewardStack(player.Context.References);
            if (rewardResult.IsRight)
            {
                workbench.OutputInventories.Add(rewardResult.AsRight);
            }
        }

        // PORTED_RVA: 0x5ea7d58
        public bool CheckVisibility(IEntity player)
        {
            if (string.IsNullOrEmpty(VisibleRequirementId))
            {
                return true;
            }

            return player.Context.References.Requirements[VisibleRequirementId].Requirement.Check(
                player,
                player.Context.Arguments);
        }

        // PORTED_RVA: 0x5ea7fa4
        public bool CheckToWork(IEntity player)
        {
            if (string.IsNullOrEmpty(WorkRequirementId))
            {
                return true;
            }

            return player.Context.References.Requirements[WorkRequirementId].Requirement.Check(
                player,
                player.Context.Arguments);
        }
    }
}
