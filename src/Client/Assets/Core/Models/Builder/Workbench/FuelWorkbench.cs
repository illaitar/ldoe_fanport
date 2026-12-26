// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.FuelWorkbench
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.TsNow;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;

namespace Assets.Core.Models.Builder.Workbench
{
    public class FuelWorkbench : Workbench<FuelWorkbenchDescription>
    {
        private double _fuel;
        private double _fuelMax;
        private readonly IInventories _fuelInventories;

        // PORTED_RVA: 0x5e7f260
        public IInventories FuelInventories => _fuelInventories;

        // PORTED_RVA: 0x5e7f268
        public double Fuel => _fuel;

        // PORTED_RVA: 0x5e7f270
        public double FuelMax => _fuelMax;

        // PORTED_RVA: 0x5e7f278
        public override bool NeedConfirmBeforeRemove => Working || _fuel > 0.0;

        // PORTED_RVA: 0x5e7f2cc
        public override IEnumerable<IInventories> AllInventories
        {
            get
            {
                yield return _inputInventories;
                yield return _outputInventories;
                yield return _fuelInventories;
            }
        }

        // PORTED_RVA: 0x5e7f380
        public FuelWorkbench(string guid, EntityContext context, FuelWorkbenchDescription description, ITsNow tsNow, IDictionary<string, object> initNode)
            : base(guid, context, description, tsNow, initNode)
        {
            _fuel = initNode.GetDouble("fuel", 0.0);
            _fuelMax = initNode.GetDouble("fuel_max", 0.0);
            bool owned = description.Owned || context.Player.IsPlayerStashesLocation();
            _fuelInventories = AddProperty("fuel_inventories", new Inventories(null, owned, initNode.TryGetNode("fuel_inventories")));
        }

        // PORTED_RVA: 0x5e7f558
        public override bool IsEmpty()
        {
            return base.IsEmpty() && _fuelInventories.OccupiedCellsCount() == 0;
        }

        // PORTED_RVA: 0x5e7f634
        protected override void OnCreationInit()
        {
            InventoryDescription desc = global::Client.Models.References.References.Instance.Inventories[_description.FuelInventory];
            _fuelInventories.AddInventory(new Inventory(null, _description.FuelInventory, 0, desc, _fuelInventories.Owned, new Dictionary<string, object>()));
        }

        // PORTED_RVA: 0x5e7f690
        protected override void OnAttach()
        {
            _fuelInventories.InventoryChange += OnInventoryChange;
            _fuelInventories.InventoryChanged += OnInventoryChanged;
        }

        // PORTED_RVA: 0x5e7f820
        protected override void OnDetach()
        {
            _fuelInventories.InventoryChange -= OnInventoryChange;
            _fuelInventories.InventoryChanged -= OnInventoryChanged;
        }

        // PORTED_RVA: 0x5e7f9b4
        protected override async IAwaiter<bool> InnerUpdate(IEntity player, double elapsedTime)
        {
            while (elapsedTime > 0.0 && CheckAward())
            {
                if (_fuel <= 0.0 && !Refuel())
                {
                    await MoveProgress(0.0);
                    await StopWork(false);
                    break;
                }
                if (!Working)
                {
                    UpdateRecipe();
                }
                double step = Math.Min(elapsedTime, _fuel);
                _fuel -= step;
                elapsedTime -= step;
                await MoveProgress(step);
            }
            if (!CheckAward())
            {
                await Clear();
            }
            if (elapsedTime > 0.0)
            {
                _fuel = Math.Max(_fuel - elapsedTime, 0.0);
            }
            return true;
        }

        // PORTED_RVA: 0x5e7fa90
        private bool Refuel()
        {
            IInventoryStack fuelStack = FindFuelStack();
            if (fuelStack == null || fuelStack.GetAmount() <= 0)
            {
                return false;
            }
            string fuelId = fuelStack.Id;
            fuelStack.ChangeAmount(-1);
            if (fuelStack.GetAmount() <= 0 || !(fuelStack is LimitedInventoryStack))
            {
                _fuelInventories.RemoveStack(fuelStack);
            }
            double addFuel = _description.Fuel[fuelId];
            _fuel += addFuel;
            _fuelMax = _fuel;
            SendAnalytics(fuelStack, 1, fuelId);
            CallInventoriesChanged();
            return true;
        }

        // PORTED_RVA: 0x5e80124
        private void SendAnalytics(IInventoryStack fuelStack, int fuelPrice, string fuelId)
        {
            if (fuelStack.GetDescription().Tags.Contains("transport_fuel"))
            {
                Context.AnalyticsManager.SendGasolineUseOnFurniture(_description.Id, fuelPrice);
            }
            if (fuelId == "gas_bottle")
            {
                Context.AnalyticsManager.SendGasBottleUseOnFurniture(_description.Id, fuelId, fuelPrice);
            }
        }

        // PORTED_RVA: 0x5e802a8
        protected override string GetFuelStack()
        {
            IInventoryStack stack = FindFuelStack();
            return stack != null ? stack.Id : string.Empty;
        }

        // PORTED_RVA: 0x5e7fe20
        private IInventoryStack FindFuelStack()
        {
            IReadOnlyDictionary<string, int> fuelMap = _description.Fuel;
            return _fuelInventories.Cells
                .Where(cell => !cell.IsEmpty())
                .Select(cell => cell.Stack)
                .FirstOrDefault(stack => fuelMap.ContainsKey(stack.Id));
        }

        // PORTED_RVA: 0x5e80374
        protected override bool CheckNeedToRestartWork()
        {
            if (!base.CheckNeedToRestartWork())
            {
                return false;
            }
            return _fuel > 0.0 || FindFuelStack() != null;
        }

        // PORTED_RVA: 0x5e803f0
        public double GetFuelMaxTs()
        {
            IInventoryStack fuelStack = FindFuelStack();
            double now = _tsNow.Now;
            double fuel = _fuel;
            double extra = fuelStack == null ? 0.0 : _description.Fuel[fuelStack.Id] * fuelStack.GetAmount();
            return now + fuel + extra;
        }

        // PORTED_RVA: 0x5e80634
        protected override async IAwaiter<IEither<IValue, IValue>> TryToStartWork(IWorkbenchRecipeDescription recipe)
        {
            if (_fuel <= 0.0 && FindFuelStack() == null)
            {
                return new Left<IValue, IValue>(new NullValue());
            }
            IEither<IValue, IValue> result = await base.TryToStartWork(recipe);
            if (result.IsRight && _fuel <= 0.0)
            {
                Refuel();
            }
            return result;
        }

        // PORTED_RVA: 0x5e8071c
        public override StopWorkbenchState GetStatusStop()
        {
            if (!Working)
            {
                return StopWorkbenchState.Stopped;
            }
            int freeCount = CountFree();
            int recipeCount = GetRecipeCount();
            double recipeTime = _description.Recipes[Recipe.Id].Generate(Context.Player);
            double timeModifier = _description.RecipesTimeModifier.Generate(Context.Player);
            double fuelRatio = (GetFuelTs() + _fuel) / (recipeTime * timeModifier);
            int fuelCount;
            StopWorkbenchState state;
            if (fuelRatio >= int.MaxValue)
            {
                fuelCount = int.MaxValue;
                state = StopWorkbenchState.Stopped;
            }
            else
            {
                fuelCount = (int)fuelRatio;
                state = StopWorkbenchState.FuelEmpty;
            }
            int minCount = fuelCount;
            if (freeCount < fuelCount)
            {
                minCount = freeCount;
                state = StopWorkbenchState.ItemsFull;
            }
            if (recipeCount < minCount)
            {
                return StopWorkbenchState.StackEmpty;
            }
            return state;
        }

        // PORTED_RVA: 0x5e8104c
        public override double GetStopTs()
        {
            double stopTs = base.GetStopTs();
            if (stopTs < 0.0)
            {
                return -1.0;
            }
            double fuelStopTs = GetTsFuelTsStop();
            return fuelStopTs <= stopTs ? fuelStopTs : stopTs;
        }

        // PORTED_RVA: 0x5e810c0
        protected double GetTsFuelTsStop()
        {
            return GetFuelTs() + LastUpdateTs + _fuel;
        }

        // PORTED_RVA: 0x5e80a4c
        private double GetFuelTs()
        {
            IReadOnlyDictionary<string, int> fuelMap = _description.Fuel;
            double total = 0.0;
            foreach (IInventory inventory in _fuelInventories.InventoryParts)
            {
                foreach (var cell in inventory.Cells)
                {
                    if (!cell.IsEmpty())
                    {
                        IInventoryStack stack = cell.Stack;
                        if (fuelMap.TryGetValue(stack.Id, out int fuelValue))
                        {
                            total += stack.GetAmount() * fuelValue;
                        }
                    }
                }
            }
            return total;
        }

        // PORTED_RVA: 0x5e81110
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            SerializeFuelWorkbench(writer);
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5e8121c
        protected void SerializeFuelWorkbench(ISerializeWriter writer)
        {
            SerializeWorkbench(writer);
            writer.NextValue();
            writer.WriteKeyValue("fuel", _fuel);
            writer.NextValue();
            writer.WriteKeyValue("fuel_max", _fuelMax);
            writer.NextValue();
            writer.WriteKeyValue("fuel_inventories", _fuelInventories);
        }
    }
}
