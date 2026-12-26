// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.AcidBathWorkbench
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.TsNow;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Models.Builder.Workbench
{
    public sealed class AcidBathWorkbench : Workbench<AcidBathWorkbenchDescription>
    {
        private IInventoryCell _inputDragBoxCell;

        public event Action OnUpdate;

        public double Filter { get; private set; }
        public IInventories FilterInventory { get; }

        // PORTED_RVA: 0x5e75cc0
        public AcidBathWorkbench(string guid, EntityContext context, AcidBathWorkbenchDescription description, ITsNow tsNow, IDictionary<string, object> initNode)
            : base(guid, context, description, tsNow, initNode)
        {
            FilterInventory = AddProperty("filter_inventories", new Inventories(null, context.Player.IsPlayerStashesLocation(), initNode.TryGetNode("filter_inventories")));
            Filter = initNode.GetDouble("filter", 0.0);
        }

        // PORTED_RVA: 0x5e75eb8
        protected override void OnCreationInit()
        {
            InventoryDescription desc = global::Client.Models.References.References.Instance.Inventories[Description.FilterInventory];
            FilterInventory.AddInventory(new Inventory(null, Description.FilterInventory, 0, desc, FilterInventory.Owned, new Dictionary<string, object>()));
        }

        // PORTED_RVA: 0x5e75f20
        protected override bool CheckNeedToRestartWork()
        {
            if (!base.CheckNeedToRestartWork())
            {
                return false;
            }
            if (Filter < 1.0 && FilterInventory.IsEmpty())
            {
                return false;
            }
            return Recipe.CheckPrice(InputInventories.InventoryParts[0]);
        }

        // PORTED_RVA: 0x5e76128
        protected override bool CheckRecipe(IWorkbenchRecipeDescription recipe)
        {
            if (!base.CheckRecipe(recipe))
            {
                return false;
            }
            return Filter >= 1.0 || !FilterInventory.IsEmpty();
        }

        // PORTED_RVA: 0x5e7622c
        protected override void OnAttach()
        {
            FilterInventory.InventoryChanged += OnFilterInventoryChanged;
            FilterInventory.InventoryChanged += OnInventoryChanged;
            FilterInventory.InventoryChange += OnInventoryChange;
            TryInitInputDragBoxCell();
            _inputDragBoxCell.StackAdded += OnInputDragBoxStackAdded;
            _inputDragBoxCell.StackRemoved += OnInputDragBoxStackRemoved;
        }

        // PORTED_RVA: 0x5e765c8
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

        // PORTED_RVA: 0x5e76990
        private void OnInputDragBoxStackAdded(IInventoryCell cell, IInventoryStack stack)
        {
            if (stack.HasBehaviours)
            {
                stack.InitBehaviours(Context, this);
            }
        }

        // PORTED_RVA: 0x5e76ab8
        private void OnInputDragBoxStackRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            if (stack.HasBehaviours)
            {
                stack.DisposeBehaviours(this);
            }
        }

        // PORTED_RVA: 0x5e76bcc
        protected override void OnDetach()
        {
            FilterInventory.InventoryChanged -= OnFilterInventoryChanged;
            FilterInventory.InventoryChanged -= OnInventoryChanged;
            FilterInventory.InventoryChange -= OnInventoryChange;
            _inputDragBoxCell.StackAdded -= OnInputDragBoxStackAdded;
            _inputDragBoxCell.StackRemoved -= OnInputDragBoxStackRemoved;
        }

        // PORTED_RVA: 0x5e76f64
        private void OnFilterInventoryChanged(IInventories inventories)
        {
            if (!FilterInventory.IsEmpty() && Filter <= 0.0)
            {
                Filter = 1.0;
            }
        }

        // PORTED_RVA: 0x5e77024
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
            if (!Working)
            {
                OnUpdate?.Invoke();
                return true;
            }
            UpdateFilter();
            if (hasStack && CheckAward())
            {
                await MoveProgress(elapsedTime);
            }
            else
            {
                await Clear();
            }
            OnUpdate?.Invoke();
            return true;
        }

        // PORTED_RVA: 0x5e77100
        protected override int CalculatePeriods(double recipeTime)
        {
            int periods = (int)(_progress / recipeTime);
            return periods > 0 ? 1 : periods;
        }

        // PORTED_RVA: 0x5e7712c
        private void UpdateFilter()
        {
            Filter = Math.Max(1.0 - _progress / GetRecipeTime(), 0.0);
        }

        // PORTED_RVA: 0x5e771d0
        protected override void OnAwardRecipe(IWorkbenchRecipeDescription recipe)
        {
            RemoveFilter();
        }

        // PORTED_RVA: 0x5e773fc
        public override async IAwaiter<bool> Skip()
        {
            bool result = await base.Skip();
            RemoveFilter();
            return result;
        }

        // PORTED_RVA: 0x5e771d4
        private void RemoveFilter()
        {
            Filter = 0.0;
            List<LimitedInventoryStack> filters = FilterInventory.GetStacksByTag<LimitedInventoryStack>("filter").ToList();
            if (filters.Count > 0)
            {
                filters[0].ChangeAmount(-1);
                if (filters[0].GetAmount() <= 0)
                {
                    FilterInventory.RemoveStack(filters[0]);
                }
            }
        }

        // PORTED_RVA: 0x5e774c4
        private void CallUpdate()
        {
            OnUpdate?.Invoke();
        }

        // PORTED_RVA: 0x5e774e0
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            SerializeFuelWorkbench(writer);
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5e775ec
        private void SerializeFuelWorkbench(ISerializeWriter writer)
        {
            SerializeWorkbench(writer);
            writer.NextValue();
            writer.WriteKeyValue("filter", Filter);
            writer.NextValue();
            writer.WriteKeyValue("filter_inventories", FilterInventory);
        }
    }
}
