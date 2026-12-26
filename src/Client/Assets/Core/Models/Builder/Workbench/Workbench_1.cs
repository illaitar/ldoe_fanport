// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.Workbench`1
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Assets.Core.Any;
using Assets.Core.Manager.LocalCommands;
using Assets.Core.Manager.ModelViews.Ads;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Builder.Workbench.ServerAdapter;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Model;
using Assets.Core.Models.Property;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.TsNow;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using UnityEngine.Pool;

namespace Assets.Core.Models.Builder.Workbench
{
    public abstract class Workbench<T> : Entity.Entity, IWorkbench, IEntity, IModel, ISerializableObject, IIdentified, IWorkbenchDataSynchronizer
        where T : IWorkbenchDescription
    {
        private static readonly Dictionary<string, string> _resourceGetTracks;

        private bool _inputChanged;
        private bool _needToUpdateRecipe;
        private IAwaiter<bool> _updateRecipeAwaiter;
        private bool _attached;
        private bool _updateInProcess;
        private bool _moveInProgress;
        private bool _analyticsInProgress;
        private bool _isWorking;
        private IWorkbenchRecipeDescription _recipe;
        protected double _progress;
        private readonly IWorkbenchFreeSkipsHandler _workbenchFreeSkipsHandler;
        private readonly BoolProperty _isEnabled;
        private readonly string _guid;
        private readonly IDictionary<string, int> _stacksTook;
        protected readonly IInventories _outputInventories;
        protected readonly IInventories _inputInventories;
        protected readonly ITsNow _tsNow;
        protected readonly T _description;
        private bool _skipProgressByMigration;

        // PORTED_RVA: 0x80ff234
        // PORTED_RVA: 0x80ff2d0
        public event WorkbenchHandler Changed;

        // PORTED_RVA: 0x80ff36c
        // PORTED_RVA: 0x80ff408
        public event WorkbenchHandler Started;

        // PORTED_RVA: 0x80ff4a4
        // PORTED_RVA: 0x80ff540
        public event WorkbenchHandler Stopped;

        // PORTED_RVA: 0x80ff5dc
        // PORTED_RVA: 0x80ff678
        public event WorkbenchHandler InventoriesChanged;

        // PORTED_RVA: 0x80ff714
        // PORTED_RVA: 0x80ff7b0
        public event Action StartWorkbenchFail;

        // PORTED_RVA: 0x80ff84c
        public string CurrentRecipeId => _recipe != null ? _recipe.Id : string.Empty;

        // PORTED_RVA: 0x80ff908
        public IWorkbenchRecipeDescription Recipe => _recipe;

        // PORTED_RVA: 0x80ff910
        public IServerWorkbenchAdapter ServerWorkbenchAdapter { get; }

        // PORTED_RVA: 0x80ff918
        public virtual IEnumerable<IInventories> AllInventories
        {
            get
            {
                yield return _inputInventories;
                yield return _outputInventories;
            }
        }

        // PORTED_RVA: 0x80ff994
        public bool Working => _isWorking;

        // PORTED_RVA: 0x80ff99c
        public virtual bool NeedConfirmBeforeRemove => _isWorking;

        // PORTED_RVA: 0x80ff9a4
        public bool IsEnabled => _isEnabled.Value;

        // PORTED_RVA: 0x80ff9c0
        // PORTED_RVA: 0x80ff9c8
        public bool IsSkipping { get; protected set; }

        // PORTED_RVA: 0x80ff9d0
        public string SkipResourceId => _recipe.SkipTimer.Resource;

        // PORTED_RVA: 0x80ffae8
        IWorkbenchDescription IWorkbench.Description => _description;

        // PORTED_RVA: 0x80ffaf0
        public T Description => _description;

        // PORTED_RVA: 0x80ffaf8
        public IInventories InputInventories => _inputInventories;

        // PORTED_RVA: 0x80ffb00
        public IInventories OutputInventories => _outputInventories;

        // PORTED_RVA: 0x80ffb08
        public double Progress => _progress;

        // PORTED_RVA: 0x80ffb10
        public string WorkbenchGuid => _guid;

        // PORTED_RVA: 0x80ffb18
        public bool UpdateInProcess => _updateInProcess;

        // PORTED_RVA: 0x80ffb20
        // PORTED_RVA: 0x80ffb28
        public double LastUpdateTs { get; private set; }

        // PORTED_RVA: 0x8105d04
        static Workbench()
        {
            _resourceGetTracks = new Dictionary<string, string>
            {
                { "resource_thermite", "thermite_get" },
                { "resource_halite", "halite_get" },
            };
        }

        // PORTED_RVA: 0x80ffb30
        protected Workbench(
            string guid,
            EntityContext context,
            T description,
            ITsNow tsNow,
            IDictionary<string, object> initNode)
            : base(description.Id, context)
        {
            _stacksTook = new Dictionary<string, int>();
            _description = description;
            ServerWorkbenchAdapter = _description.GetBuildServerAdapter();
            _tsNow = tsNow;

            bool inputOwned = description.Owned || context.Player.IsPlayerStashesLocation();
            _inputInventories = new Inventories(this, inputOwned, initNode.TryGetNode("input_inventories"));

            bool outputOwned = description.Owned || context.Player.IsPlayerStashesLocation();
            _outputInventories = new Inventories(this, outputOwned, initNode.TryGetNode("output_inventories"));

            _guid = guid;
            AddProperty("input_inventories", _inputInventories);
            AddProperty("inventories", _outputInventories);
            AddProperty("position", new Vector3Property(global::UnityEngine.Vector3.zero));

            LastUpdateTs = initNode.GetDouble("last_update");
            string recipeId = initNode.GetString("recipe", string.Empty);
            bool hasValidRecipe = false;
            if (!string.IsNullOrEmpty(recipeId)
                && context.References.WorkbenchRecipes.ContainsKey(recipeId)
                && _description.Recipes.ContainsKey(recipeId))
            {
                _progress = initNode.GetDouble("progress");
                _recipe = context.References.WorkbenchRecipes[recipeId];
                hasValidRecipe = true;
            }
            else
            {
                _progress = 0.0;
                _recipe = null;
            }

            bool isWorking = initNode.GetBool("is_working", false);
            _isWorking = hasValidRecipe && isWorking;

            _isEnabled = new BoolProperty(initNode.GetBool("enable", true));
            _workbenchFreeSkipsHandler = context.Player.WorkbenchFreeSkips.GetSkipsHandler(description.Id);

            Awaiter<bool> awaiter = new Awaiter<bool>();
            awaiter.Complete(true);
            _updateRecipeAwaiter = awaiter;

            _skipProgressByMigration = hasValidRecipe && initNode.GetBool("skip_progress", false);

            _isEnabled.Changed += OnEnableChanged;
            _outputInventories.StackAmountChanged += SendAnalyticsOnOutputStackChanged;
        }

        // PORTED_RVA: 0x8100504
        private void OnEnableChanged(IProperty property)
        {
            if (_isEnabled.Value)
            {
                _needToUpdateRecipe = true;
            }
        }

        // PORTED_RVA: 0x8100538
        public void CreationInit()
        {
            InitInventories(_description.InputInventory, _inputInventories);
            InitInventories(_description.OutputInventory, _outputInventories);
            OnCreationInit();
        }

        // PORTED_RVA: 0x8100668
        public async IAwaiter<bool> SyncRecipe()
        {
            return await ServerWorkbenchAdapter.SyncRecipe(this);
        }

        // PORTED_RVA: 0x8100730
        public double GetInverseProgress()
        {
            return _recipe != null ? GetRecipeTime() - _progress : 0.0;
        }

        // PORTED_RVA: 0x810075c
        public double GetClampProgress()
        {
            return _recipe != null ? _progress / GetRecipeTime() : 0.0;
        }

        // PORTED_RVA: 0x810078c
        public virtual bool IsEmpty()
        {
            return _inputInventories.OccupiedCellsCount() == 0
                && _outputInventories.OccupiedCellsCount() == 0;
        }

        protected abstract void OnCreationInit();

        // PORTED_RVA: 0x81008ac
        protected void InitInventories(string inventoryId, IInventories inventories)
        {
            InventoryDescription descr = global::Client.Models.References.References.Instance.Inventories[inventoryId];
            inventories.AddInventory(
                new Inventory(
                    this,
                    inventoryId,
                    0,
                    descr,
                    inventories.Owned,
                    new Dictionary<string, object>()));
        }

        // PORTED_RVA: 0x8100aa8
        public async IAwaiter<bool> Update(double elapsedTime = 0d)
        {
            if (_updateInProcess)
            {
                return false;
            }

            _updateInProcess = true;
            if (elapsedTime == 0.0)
            {
                elapsedTime = _tsNow.Now - LastUpdateTs;
            }

            if (_isWorking && !_isEnabled.Value)
            {
                await StopWork();
            }

            if (_needToUpdateRecipe)
            {
                await InnerUpdateRecipe();
            }

            _needToUpdateRecipe = false;
            Detach();
            await InnerUpdate(Context.Player, elapsedTime);
            Attach();
            _updateInProcess = false;
            LastUpdateTs += elapsedTime;
            return true;
        }

        protected abstract IAwaiter<bool> InnerUpdate(IEntity player, double elapsedTime);

        // PORTED_RVA: 0x8100b84
        public void Attach()
        {
            if (_attached)
            {
                return;
            }

            _attached = true;
            _inputInventories.InventoryChange += OnInventoryChange;
            _inputInventories.InventoryChanged += OnInventoryChanged;
            _outputInventories.InventoryChange += OnInventoryChange;
            _outputInventories.InventoryChanged += OnInventoryChanged;
            OnAttach();
        }

        // PORTED_RVA: 0x8100e4c
        public void Detach()
        {
            if (!_attached)
            {
                return;
            }

            _attached = false;
            _inputInventories.InventoryChange -= OnInventoryChange;
            _inputInventories.InventoryChanged -= OnInventoryChanged;
            _outputInventories.InventoryChange -= OnInventoryChange;
            _outputInventories.InventoryChanged -= OnInventoryChanged;
            OnDetach();
        }

        protected abstract void OnAttach();

        protected abstract void OnDetach();

        // PORTED_RVA: 0x8101118
        protected void OnInventoryChange(IInventories inventories)
        {
            Update(0.0);
        }

        // PORTED_RVA: 0x810112c
        protected async void OnInventoryChanged(IInventories inventories)
        {
            _inputChanged = true;
            await InnerUpdateRecipe();
            CallInventoriesChanged();
        }

        // PORTED_RVA: 0x81011b8
        protected bool CheckLocationDestroyed()
        {
            return Context.Location == null;
        }

        // PORTED_RVA: 0x81011e4
        protected virtual async IAwaiter<bool> InnerUpdateRecipe()
        {
            if (_updateRecipeAwaiter.IsCompleted)
            {
                _updateRecipeAwaiter = UpdateRecipeRoutine();
            }

            return await _updateRecipeAwaiter;
        }

        // PORTED_RVA: 0x81012ac
        protected async IAwaiter<bool> UpdateRecipeRoutine()
        {
            if (CheckLocationDestroyed())
            {
                return true;
            }

            if (_recipe == null)
            {
                return await SetNewRecipeAndStart();
            }

            if (!CheckRecipe(_recipe))
            {
                return await Clear();
            }

            if (_inputChanged)
            {
                _inputChanged = false;
                int currentPriceCount = _recipe.Price.Count;
                foreach (string recipeId in _description.Recipes.Keys)
                {
                    IWorkbenchRecipeDescription candidate = Context.References.WorkbenchRecipes[recipeId];
                    if (candidate.Price.Count > currentPriceCount && CheckRecipe(candidate))
                    {
                        await Clear();
                        return await SetNewRecipeAndStart();
                    }
                }
            }

            if (CheckNeedToRestartWork())
            {
                var startResult = await TryToStartWork(_recipe);
                if (startResult.IsLeft)
                {
                    return await Clear();
                }
            }

            return true;
        }

        // PORTED_RVA: 0x8101378
        protected async IAwaiter<bool> SetNewRecipeAndStart()
        {
            foreach (string recipeId in _description.Recipes.Keys.OrderByDescending(
                id => Context.References.WorkbenchRecipes[id].Price.Count))
            {
                IWorkbenchRecipeDescription recipe = Context.References.WorkbenchRecipes[recipeId];
                if (CheckRecipe(recipe))
                {
                    var result = await TryToStartWork(recipe);
                    return result.IsRight;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x8101444
        protected void SetRecipe(IWorkbenchRecipeDescription recipe)
        {
            if (_recipe != recipe)
            {
                _recipe = recipe;
                _progress = 0.0;
                LastUpdateTs = _tsNow.Now;
            }
        }

        // PORTED_RVA: 0x8101510
        protected virtual bool CheckNeedToRestartWork()
        {
            return !_isWorking && _recipe != null && CheckRecipe(_recipe);
        }

        // PORTED_RVA: 0x8101538
        protected virtual bool CheckRecipe(IWorkbenchRecipeDescription recipe)
        {
            return CheckRecipePrice(recipe)
                && recipe.CheckToWork(Context.Player)
                && recipe.CheckAward(Context.References, _outputInventories)
                && CheckRecipeInput(recipe);
        }

        // PORTED_RVA: 0x81016d0
        protected async IAwaiter<bool> MoveProgress(double addProgress)
        {
            if (_moveInProgress || !_isWorking)
            {
                return false;
            }

            _moveInProgress = true;
            _progress += addProgress;
            double recipeTime = GetRecipeTime();
            int periods = CalculatePeriods(recipeTime);

            for (int i = 0; i < periods; i++)
            {
                if (!CheckAward())
                {
                    await Clear();
                    break;
                }

                if (Context.Location == null)
                {
                    break;
                }

                IWorkbenchRecipeDescription currentRecipe = _recipe;
                var moveResult = await ServerWorkbenchAdapter.MoveProgressOnce(
                    Context,
                    ServerWorkbenchCommandContext.GetMoveWorkbenchProgressContext(
                        Context.Location.Id,
                        _guid,
                        _description.Id,
                        currentRecipe.Id));

                if (moveResult.Item1.IsLeft)
                {
                    if (moveResult.Item2)
                    {
                        _moveInProgress = false;
                        return false;
                    }

                    await StopWork();
                    break;
                }

                AwardRecipe(currentRecipe);
                _progress = Math.Max(0.0, _progress - recipeTime);
            }

            _progress %= recipeTime;
            await InnerUpdateRecipe();
            _moveInProgress = false;
            return true;
        }

        // PORTED_RVA: 0x81017ac
        protected virtual int CalculatePeriods(double recipeTime)
        {
            int periodsByTime = (int)(_progress / recipeTime);
            int maxPeriods = int.MaxValue;
            foreach (ValueTuple<string, IntPrivate> price in _recipe.Price)
            {
                int amount = _inputInventories.GetStackAmount(price.Item1);
                int priceValue = price.Item2.GetValue();
                int count = priceValue != 0 ? amount / priceValue : 0;
                if (count < maxPeriods)
                {
                    maxPeriods = count;
                }
            }

            if (_skipProgressByMigration)
            {
                _skipProgressByMigration = false;
                return maxPeriods;
            }

            return Math.Min(periodsByTime, maxPeriods);
        }

        // PORTED_RVA: 0x8101a84
        public double GetRecipeTime()
        {
            if (_recipe == null)
            {
                return 0.0;
            }

            return _description.Recipes[_recipe.Id].Generate(Context.Player)
                * _description.RecipesTimeModifier.Generate(Context.Player);
        }

        // PORTED_RVA: 0x8101dbc
        protected async IAwaiter<bool> Clear()
        {
            if (_isWorking || _recipe != null)
            {
                if (!await StopWork(true))
                {
                    return false;
                }

                SetRecipe(null);
            }

            return true;
        }

        // PORTED_RVA: 0x8101e84
        public bool CheckAward()
        {
            if (_recipe == null)
            {
                return false;
            }

            return _recipe.CheckAward(Context.References, _outputInventories);
        }

        // PORTED_RVA: 0x8101f50
        private bool CheckRecipeInput(IWorkbenchRecipeDescription recipe)
        {
            return recipe.Price.All(
                price => _inputInventories.GetStacksById(price.Item1).All(
                    stack => recipe.CheckInput(Context.References, stack)));
        }

        // PORTED_RVA: 0x81020c0
        protected virtual bool CheckRecipePrice(IWorkbenchRecipeDescription recipe)
        {
            return recipe.Price.All(
                price => _inputInventories.GetStackAmount(price.Item1) >= price.Item2.GetValue());
        }

        // PORTED_RVA: 0x81021d0
        public int SkipPriceAmount()
        {
            if (!CheckAward())
            {
                return 1;
            }

            return (int)GetSkipPriceAmount();
        }

        // PORTED_RVA: 0x810221c
        protected virtual double GetSkipPriceAmount()
        {
            if (_recipe == null)
            {
                return 0.0;
            }

            return Math.Max(
                1.0,
                _recipe.SkipTimer.Generate(Math.Max(0.0, GetRecipeTime() - _progress)));
        }

        // PORTED_RVA: 0x81023b0
        public async IAwaiter<WorkbenchSkipAvailabilityData> CheckSkip()
        {
            await Update();
            if (Context.Location == null)
            {
                return new WorkbenchSkipAvailabilityData(false, (false, false), false, false);
            }

            bool paidAvailable = CheckSkipPrice();
            if (!CheckAward())
            {
                return new WorkbenchSkipAvailabilityData(false, (false, paidAvailable), false, false);
            }

            bool canFinish = ServerWorkbenchAdapter.CheckFinishRecipe(
                Context,
                ServerWorkbenchCommandContext.GetCommonWorkbenchContext(
                    Context.Location.Id,
                    _guid,
                    _description.Id));
            if (!canFinish)
            {
                return new WorkbenchSkipAvailabilityData(false, (false, paidAvailable), false, false);
            }

            bool canCraft = CheckRecipe(_recipe);
            bool adsAvailable = Context.ModelView.AdsModelView.CheckAvailable(Context, "skip_workbenches");
            bool freeAvailable = _workbenchFreeSkipsHandler.FreeSkipAvailable(_recipe.Id);
            return new WorkbenchSkipAvailabilityData(
                true,
                (paidAvailable && canCraft, paidAvailable),
                adsAvailable,
                freeAvailable);
        }

        // PORTED_RVA: 0x8102478
        public bool CheckSkipPrice()
        {
            if (_recipe == null)
            {
                return false;
            }

            double skipPrice = GetSkipPriceAmount();
            long available;
            if (_description.UseSyncResources)
            {
                available = Context.SyncModels.UserModel.Resources[_recipe.SkipTimer.Resource].Amount;
            }
            else
            {
                available = (long)Context.Player.Resources[_recipe.SkipTimer.Resource].GetAmount();
            }

            return skipPrice <= available;
        }

        // PORTED_RVA: 0x8102a34
        public async IAwaiter<bool> SkipByAds()
        {
            WorkbenchSkipAvailabilityData skipData = await CheckSkip();
            if (!skipData.SkipByAdsAvailable)
            {
                return false;
            }

            if (Context.Location == null)
            {
                return false;
            }

            Arguments.Arguments args = new Arguments.Arguments(null);
            args.AddString("sublabel", _description.Id);
            IClientCommand command = ServerWorkbenchAdapter.GetSkipByAdsCommand(
                Context,
                ServerWorkbenchCommandContext.GetCommonWorkbenchContext(
                    Context.Location.Id,
                    _guid,
                    _description.Id));
            SkipWorkbenchLocalCommand localCommand = new SkipWorkbenchLocalCommand(
                Context.Player,
                command,
                this,
                Context.Location.Id);
            RewardedAdsContext adsContext = new RewardedAdsContext(
                Context,
                "skip_workbenches",
                command,
                null,
                null,
                args);
            bool adsResult = await Context.LocalCommandController.TryExecuteAction<IAdsContext>(
                localCommand,
                Context.ModelView.AdsModelView.ShowAds,
                adsContext);
            if (!adsResult)
            {
                return false;
            }

            return await Skip();
        }

        // PORTED_RVA: 0x8102afc
        public int GetFreeSkipsCount()
        {
            if (!CheckAward())
            {
                return 0;
            }

            return _workbenchFreeSkipsHandler.GetFreeSkipsCount(_recipe.Id);
        }

        // PORTED_RVA: 0x8102c38
        public async IAwaiter<bool> SkipForFree()
        {
            if (!CheckAward())
            {
                return false;
            }

            string recipeId = _recipe.Id;
            if (await Skip())
            {
                _workbenchFreeSkipsHandler.ConsumeSkip(recipeId);
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x8102d04
        public virtual async IAwaiter<bool> Skip()
        {
            IsSkipping = true;
            await Update();
            Detach();
            if (CheckAward())
            {
                SetProgress(0.0, _tsNow.Now);
                AwardRecipe(_recipe);
            }

            Attach();
            await InnerUpdateRecipe();
            bool result = await Update();
            IsSkipping = false;
            return result;
        }

        // PORTED_RVA: 0x8102dcc
        public virtual StopWorkbenchState GetStatusStop()
        {
            if (!_isWorking)
            {
                return StopWorkbenchState.Stopped;
            }

            return CountFree() <= GetRecipeCount()
                ? StopWorkbenchState.ItemsFull
                : StopWorkbenchState.StackEmpty;
        }

        // PORTED_RVA: 0x8102e10
        public void UpdateRecipe()
        {
            _needToUpdateRecipe = true;
        }

        // PORTED_RVA: 0x8102e1c
        public virtual double GetStopTs()
        {
            if (!_isWorking)
            {
                return -1.0;
            }

            double recipeTime = GetRecipeTime();
            int free = CountFree();
            int count = GetRecipeCount();
            return LastUpdateTs + (recipeTime * Math.Min(count, free) - _progress);
        }

        // PORTED_RVA: 0x8102ed4
        protected int CountFree()
        {
            IEither<global::Models.Unit.Unit, IInventoryStack> reward = _recipe.GetRecipeRewardStack(Context.References);
            if (reward.IsLeft)
            {
                return 1;
            }

            int freeSpace = _outputInventories.StackAmountFreeSpace(reward.AsRight);
            int amount = reward.AsRight.GetAmount();
            return amount != 0 ? freeSpace / amount : 0;
        }

        // PORTED_RVA: 0x81031d0
        protected int GetRecipeCount()
        {
            int minCount = int.MaxValue;
            foreach (ValueTuple<string, IntPrivate> price in _recipe.Price)
            {
                int amount = _inputInventories.GetStackAmount(price.Item1);
                int priceVal = price.Item2.GetValue();
                int count = priceVal != 0 ? amount / priceVal : 0;
                if (count < minCount)
                {
                    minCount = count;
                }
            }

            return minCount;
        }

        // PORTED_RVA: 0x8103434
        protected void AwardRecipe(IWorkbenchRecipeDescription recipe)
        {
            if (recipe == null || !CheckRecipe(recipe))
            {
                return;
            }

            Dictionary<string, int> beforeAmounts = CollectionPool<Dictionary<string, int>, KeyValuePair<string, int>>.Get();
            FillStackIdToAmountInOutputInventoriesForAnalytics(beforeAmounts);
            recipe.Make(Context.Player, this);
            SendCraftAnalytics(recipe.Id, beforeAmounts);
            CollectionPool<Dictionary<string, int>, KeyValuePair<string, int>>.Release(beforeAmounts);

            if (_description.SendRecipeAnalyticsDescription != null)
            {
                WorkbenchSendRecipeAnalyticsDescription analyticsDescr = _description.SendRecipeAnalyticsDescription;
                Context.AnalyticsManager.CustomTrack(
                    true,
                    true,
                    analyticsDescr.Category,
                    analyticsDescr.Action,
                    recipe.RewardStack.Item1,
                    recipe.RewardStack.Item2.GetValue(),
                    recipe.Id);
            }

            CallInventoriesChanged();
            OnAwardRecipe(recipe);
        }

        // PORTED_RVA: 0x81038a4
        protected virtual void OnAwardRecipe(IWorkbenchRecipeDescription recipe)
        {
        }

        // PORTED_RVA: 0x81038a8
        protected virtual async IAwaiter<IEither<IValue, IValue>> TryToStartWork(IWorkbenchRecipeDescription recipe)
        {
            if (Context.Location == null)
            {
                return new Left<IValue, IValue>(new StringValue("Location is null"));
            }

            var startResult = await ServerWorkbenchAdapter.Start(
                Context,
                ServerWorkbenchCommandContext.GetStartWorkbenchContext(
                    Context.Location.Id,
                    _guid,
                    _description.Id,
                    recipe.Id,
                    GetFuelStack()));

            if (startResult.Item1.IsLeft)
            {
                StartWorkbenchFail?.Invoke();
                return startResult.Item1;
            }

            SetRecipe(recipe);
            ChangeWorkingState(true);
            return new Right<IValue, IValue>(new NullValue());
        }

        // PORTED_RVA: 0x8103988
        protected virtual string GetFuelStack()
        {
            return string.Empty;
        }

        // PORTED_RVA: 0x81039a0
        public async IAwaiter<bool> StopWork(bool force = false)
        {
            if (!_isWorking && !force)
            {
                return false;
            }

            if (Context.Location == null)
            {
                return false;
            }

            var stopResult = await ServerWorkbenchAdapter.Stop(
                Context,
                ServerWorkbenchCommandContext.GetCommonWorkbenchContext(
                    Context.Location.Id,
                    _guid,
                    _description.Id));

            if (stopResult.Item1.IsRight)
            {
                ChangeWorkingState(false);
            }

            return stopResult.Item1.IsRight;
        }

        // PORTED_RVA: 0x8103a78
        private void ChangeWorkingState(bool value)
        {
            if (_isWorking == value)
            {
                return;
            }

            LastUpdateTs = _tsNow.Now;
            _isWorking = value;
            if (value)
            {
                OnStarted();
                CallStarted();
            }
            else
            {
                OnStopped();
                CallStopped();
            }
        }

        // PORTED_RVA: 0x8103b98
        void IWorkbenchDataSynchronizer.SynchronizeWorkingState(bool value)
        {
            ChangeWorkingState(value);
        }

        // PORTED_RVA: 0x8103ba8
        void IWorkbenchDataSynchronizer.SynchronizeRecipeProgress(double progress, double lastUpdateTs)
        {
            SetProgress(progress, lastUpdateTs);
        }

        // PORTED_RVA: 0x8103bb4
        private void SetProgress(double progress, double lastUpdateTs)
        {
            _progress = progress;
            LastUpdateTs = lastUpdateTs;
        }

        // PORTED_RVA: 0x8103bc0
        private void SendAnalyticsOnOutputStackChanged(string stackId, int prevAmount, int newAmount)
        {
            if (Context.GameLoaded && CheckSendTookAnalytics(stackId, prevAmount, newAmount))
            {
                SendStackTookAnalyticsAsync(stackId, prevAmount - newAmount);
                OnSendTookAnalytics();
            }
        }

        // PORTED_RVA: 0x8103c54
        protected virtual bool CheckSendTookAnalytics(string stackId, int prevAmount, int newAmount)
        {
            return _description.SendTookAnalytics && newAmount < prevAmount;
        }

        // PORTED_RVA: 0x8103d18
        protected virtual void OnSendTookAnalytics()
        {
        }

        // PORTED_RVA: 0x8103d1c
        private async void SendStackTookAnalyticsAsync(string stackId, int tookAmount)
        {
            _stacksTook.TryGetValue(stackId, out int current);
            _stacksTook[stackId] = current + tookAmount;
            if (_analyticsInProgress)
            {
                return;
            }

            _analyticsInProgress = true;
            await Task.Yield();
            await Task.Yield();

            foreach (KeyValuePair<string, int> kvp in _stacksTook)
            {
                SendTookAnalytics(
                    _description.AnalyticsCategory,
                    _description.AnalyticsTakeAction,
                    _description.Id,
                    kvp.Key,
                    kvp.Value);
            }

            _stacksTook.Clear();
            _analyticsInProgress = false;
        }

        // PORTED_RVA: 0x8103dc8
        protected virtual void SendTookAnalytics(
            string category,
            string takeAction,
            string workbenchId,
            string stackId,
            int amount)
        {
            Context.AnalyticsManager.WorkbenchResultTooked(category, takeAction, workbenchId, stackId, amount);
        }

        // PORTED_RVA: 0x8103dec
        private void FillStackIdToAmountInOutputInventoriesForAnalytics(
            Dictionary<string, int> stackIdToAmountInOutputInventories)
        {
            if (!_description.SendCraftAnalytics)
            {
                return;
            }

            foreach (IInventoryStack stack in _outputInventories.Stacks)
            {
                if (stackIdToAmountInOutputInventories.ContainsKey(stack.Id))
                {
                    stackIdToAmountInOutputInventories[stack.Id] -= stack.GetAmount();
                }
                else
                {
                    stackIdToAmountInOutputInventories.Add(stack.Id, -stack.GetAmount());
                }
            }
        }

        // PORTED_RVA: 0x8104450
        private void SendCraftAnalytics(
            string recipeId,
            Dictionary<string, int> stackIdToAmountInOutputInventories)
        {
            if (!_description.SendCraftAnalytics)
            {
                return;
            }

            foreach (IInventoryStack stack in _outputInventories.Stacks)
            {
                if (stackIdToAmountInOutputInventories.ContainsKey(stack.Id))
                {
                    stackIdToAmountInOutputInventories[stack.Id] += stack.GetAmount();
                }
                else
                {
                    stackIdToAmountInOutputInventories.Add(stack.Id, stack.GetAmount());
                }
            }

            foreach (KeyValuePair<string, int> kvp in stackIdToAmountInOutputInventories.Where(s => s.Value > 0))
            {
                Context.AnalyticsManager.CustomTrack(
                    true,
                    true,
                    _description.AnalyticsCategory,
                    "craft",
                    _description.Id,
                    kvp.Value,
                    kvp.Key);
            }

            SendResourceGetAnalytics("dragbox", recipeId);
        }

        // PORTED_RVA: 0x8105010
        protected void SendResourceGetAnalytics(string action, string recipeId)
        {
            foreach (IInventoryStack stack in _outputInventories.Stacks)
            {
                if (_resourceGetTracks.TryGetValue(stack.Id, out string category))
                {
                    Context.AnalyticsManager.CustomTrack(
                        true,
                        true,
                        category,
                        action,
                        recipeId,
                        stack.GetAmount(),
                        string.Empty);
                }
            }
        }

        // PORTED_RVA: 0x8105520
        protected virtual void OnStarted()
        {
        }

        // PORTED_RVA: 0x8105524
        protected virtual void OnStopped()
        {
        }

        // PORTED_RVA: 0x8105528
        private void CallStarted()
        {
            Started?.Invoke(this);
            Changed?.Invoke(this);
        }

        // PORTED_RVA: 0x8105574
        private void CallStopped()
        {
            Stopped?.Invoke(this);
            Changed?.Invoke(this);
        }

        // PORTED_RVA: 0x81055c0
        public void Disable()
        {
            _isEnabled.Value = false;
        }

        // PORTED_RVA: 0x81055e0
        public void Enable()
        {
            _isEnabled.Value = true;
        }

        // PORTED_RVA: 0x8105600
        protected void CallInventoriesChanged()
        {
            InventoriesChanged?.Invoke(this);
            Changed?.Invoke(this);
        }

        // PORTED_RVA: 0x810564c
        protected void CallChanged()
        {
            Changed?.Invoke(this);
        }

        // PORTED_RVA: 0x810566c
        protected void SerializeWorkbench(ISerializeWriter writer)
        {
            writer.WriteKeyValue("input_inventories", _inputInventories);
            writer.NextValue();
            writer.WriteKeyValue("output_inventories", _outputInventories);
            writer.NextValue();
            writer.WriteKeyValue("last_update", LastUpdateTs);
            writer.NextValue();
            writer.WriteKeyValue("progress", _progress);
            writer.NextValue();
            writer.WriteKeyValue("recipe", _recipe != null ? _recipe.Id : string.Empty);
            writer.NextValue();
            writer.WriteKeyValue("is_working", _isWorking);
            writer.NextValue();
            writer.WriteKeyValue("enable", _isEnabled);
        }
    }
}
