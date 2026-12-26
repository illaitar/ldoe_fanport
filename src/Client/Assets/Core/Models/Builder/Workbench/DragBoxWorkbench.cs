// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.DragBoxWorkbench
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Shop.ShopInboxItem;
using Assets.Core.Models.TsNow;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Models.Builder.Workbench
{
    public class DragBoxWorkbench : Workbench<WorkbenchDescription>
    {
        private IInventoryCell _inputDragBoxCell;
        private bool _staleItemsChecked;

        public event Action OnUpdate;

        // PORTED_RVA: 0x5e79fe8
        public DragBoxWorkbench(string guid, EntityContext context, WorkbenchDescription description, ITsNow tsNow, IDictionary<string, object> initNode)
            : base(guid, context, description, tsNow, initNode)
        {
        }

        // PORTED_RVA: 0x5e7a0c8
        protected override void OnCreationInit()
        {
        }

        // PORTED_RVA: 0x5e7a0cc
        protected override async IAwaiter<bool> InnerUpdateRecipe()
        {
            return true;
        }

        // PORTED_RVA: 0x5e7a17c
        protected override async IAwaiter<bool> InnerUpdate(IEntity player, double elapsedTime)
        {
            bool UpdateInputDragBoxStackBehaviour()
            {
                TryInitInputDragBoxCell();
                if (!_inputDragBoxCell.IsEmpty() && _inputDragBoxCell.Stack.HasBehaviours)
                {
                    _inputDragBoxCell.Stack.UpdateBehaviours(Context, _inputDragBoxCell, elapsedTime);
                }
                return !_inputDragBoxCell.IsEmpty();
            }

            bool hasStack = UpdateInputDragBoxStackBehaviour();
            if (!_staleItemsChecked)
            {
                _staleItemsChecked = true;
                IWorkbenchRecipeDescription recipe = GetCurrentRecipeByStack();
                if (recipe != null)
                {
                    SendStaleInputStacksToInbox(recipe);
                }
            }
            if (!Working)
            {
                return true;
            }
            bool result;
            if (hasStack && CheckAward() && CheckRecipe(Recipe))
            {
                result = await MoveProgress(elapsedTime);
            }
            else
            {
                result = await Clear();
            }
            OnUpdate?.Invoke();
            return result;
        }

        // PORTED_RVA: 0x5e7a258
        protected override void OnAttach()
        {
            TryInitInputDragBoxCell();
            _inputDragBoxCell.StackAdded += OnInputDragBoxStackAdded;
            _inputDragBoxCell.StackRemoved += OnInputDragBoxStackRemoved;
        }

        // PORTED_RVA: 0x5e7a7d0
        protected override void OnDetach()
        {
            _inputDragBoxCell.StackAdded -= OnInputDragBoxStackAdded;
            _inputDragBoxCell.StackRemoved -= OnInputDragBoxStackRemoved;
        }

        // PORTED_RVA: 0x5e7a978
        private void OnInputDragBoxStackAdded(IInventoryCell cell, IInventoryStack stack)
        {
            if (stack.HasBehaviours)
            {
                stack.InitBehaviours(Context, this);
            }
        }

        // PORTED_RVA: 0x5e7aaa0
        private void OnInputDragBoxStackRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            if (stack.HasBehaviours)
            {
                stack.DisposeBehaviours(this);
            }
        }

        // PORTED_RVA: 0x5e7a408
        private void TryInitInputDragBoxCell()
        {
            if (_inputDragBoxCell != null)
            {
                return;
            }
            _inputDragBoxCell = InputInventories.InventoryParts[0].Cells[0];
            if (!_inputDragBoxCell.IsEmpty() && _inputDragBoxCell.Stack.HasBehaviours)
            {
                _inputDragBoxCell.Stack.InitBehaviours(Context, this);
            }
        }

        // PORTED_RVA: 0x5e7abb4
        public IWorkbenchRecipeDescription GetCurrentRecipeByStack()
        {
            if (_inputDragBoxCell.IsEmpty())
            {
                return null;
            }
            foreach (string recipeId in Description.Recipes.Keys)
            {
                IWorkbenchRecipeDescription recipe = Context.References.WorkbenchRecipes[recipeId];
                if (recipe.Price[0].Item1 == _inputDragBoxCell.Stack.Id)
                {
                    return recipe;
                }
            }
            return null;
        }

        // PORTED_RVA: 0x5e7b18c
        public bool CheckRecipeReady()
        {
            IWorkbenchRecipeDescription recipe = GetCurrentRecipeByStack();
            if (recipe == null)
            {
                return false;
            }
            return CheckRecipe(recipe);
        }

        // PORTED_RVA: 0x5e7b1c0
        public void StartWorkbench()
        {
            if (!Working)
            {
                UpdateRecipeRoutine();
            }
        }

        // PORTED_RVA: 0x5e7b228
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            SerializeWorkbench(writer);
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5e7b354
        private void SendStaleInputStacksToInbox(IWorkbenchRecipeDescription recipe)
        {
            HashSet<string> validIds = new HashSet<string>(recipe.Price.Select(p => p.Item1));
            foreach (IInventoryCell cell in InputInventories.Cells)
            {
                if (cell != _inputDragBoxCell && !cell.IsEmpty() && !validIds.Contains(cell.Stack.Id))
                {
                    string stackId = cell.Stack.Id;
                    int amount = cell.Stack.GetAmount();
                    if (Context.References.ShopInboxItemsDescription.Items.TryGetValue(stackId, out ShopInboxItemDescription _))
                    {
                        cell.Clear();
                        Context.Player.ShopInbox.Add(stackId, amount, Context.Player);
                    }
                    else
                    {
                        cell.Clear();
                    }
                }
            }
        }

        // PORTED_RVA: 0x5e7bd6c
        protected override void OnAwardRecipe(IWorkbenchRecipeDescription recipe)
        {
            base.OnAwardRecipe(recipe);
            ItemPerkBonusAwarder.TryAward(Context.References.ItemPerkBonuses.DragBoxes, recipe.Id, Context.Player, OutputInventories);
        }
    }
}
