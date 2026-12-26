// PORTED_CLASS: Assets.Core.Models.Trader.PlayerTraderModel
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.BoolFlags;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.TsNow;
using Assets.Core.Models.Users;
using Client.Models.References;
using Extensions;
using Models.Model.GlobalTimers;

namespace Assets.Core.Models.Trader
{
    public sealed class PlayerTraderModel : IPlayerTraderModel, IModel, ISerializableObject
    {
        private readonly References _references;
        private readonly Player _player;
        private readonly List<ITraderRecipeDescription> _traderRecipeDescriptionList = new List<ITraderRecipeDescription>();
        private readonly List<int> _purchasedItems = new List<int>();
        private ITraderDescription _trader;
        private IGlobalTimer _expiringTimer;
        private double _lastTimeCompletionTs;
        private bool _hasTimerSubscription;

        // PORTED_RVA: 0x5b92a68
        // PORTED_RVA: 0x5b92b04
        public event Action Changed;

        // PORTED_RVA: 0x5b92ba0
        // PORTED_RVA: 0x5b92c3c
        public event Action RecipeRewardItemsChanged;

        // PORTED_RVA: 0x5b92cd8
        // PORTED_RVA: 0x5b92d74
        public event Action TraderDescriptionChanged;

        // PORTED_RVA: 0x5b92e10
        // PORTED_RVA: 0x5b92ec0
        public event Action<bool> TraderBlockStateChanged;

        // PORTED_RVA: 0x5b92f70
        public bool IsSerializable => _trader != null;

        // PORTED_RVA: 0x5b92f80
        // PORTED_RVA: 0x5b92f88
        public string RecipeId { get; private set; }

        // PORTED_RVA: 0x5b92f90
        public string TraderName { get; }

        // PORTED_RVA: 0x5b92f98
        public bool HasTimer => _expiringTimer != null;

        // PORTED_RVA: 0x5b92fa8
        public BoolFlags.BoolFlags BoolFlags { get; }

        // PORTED_RVA: 0x5b92fb0
        public ITraderDescription Trader => _trader;

        // PORTED_RVA: 0x5b92fb8
        public List<ITraderRecipeDescription> RecipeDescriptionList => _traderRecipeDescriptionList;

        // PORTED_RVA: 0x5b92fc0
        public List<int> PurchasedItemsList => _purchasedItems;

        // PORTED_RVA: 0x5b92fc8
        public PlayerTraderModel(References references, Player player, string traderName, IDictionary<string, object> initNode)
        {
            _references = references;
            _player = player;
            TraderName = traderName;
            string traderId = initNode.GetString("trader");
            if (string.IsNullOrEmpty(traderId))
            {
                BoolFlags = new BoolFlags.BoolFlags(references.BoolFlags["traders"], new List<string>());
                return;
            }
            _trader = references.Traders[traderId];
            RecipeId = initNode.GetString("recipe_id");
            BoolFlags = new BoolFlags.BoolFlags(references.BoolFlags["traders"], initNode.GetHashSetString("bool_flags"));
            List<string> recipeList = initNode.GetStringList("recipe_list");
            for (int i = 0; i < recipeList.Count; i++)
            {
                string recipeId = recipeList[i];
                _traderRecipeDescriptionList.Add(player.Context.References.TraderRecipes[recipeId]);
            }
            _purchasedItems = initNode.GetIntList("purchased_items");
            InitTimer(initNode);
        }

        // PORTED_RVA: 0x5b93490
        private void InitTimer(IDictionary<string, object> initNode)
        {
            if (_trader.HasTimer)
            {
                _lastTimeCompletionTs = initNode.GetDouble("last_ts", _player.TsNow.Now);
                _expiringTimer = _player.Context.GlobalTimersModelView.GlobalTimers[_trader.ResetGlobalTimerId];
                _player.Context.GlobalTimersModelView.AddCompletionCallback(_trader.ResetGlobalTimerId, OnExpiringResourceChanged);
                _hasTimerSubscription = true;
            }
        }

        // PORTED_RVA: 0x5b937e0
        public void TryToReload()
        {
            if (_trader.HasTimer && _expiringTimer.GetCompletionInfo(TimeSpan.FromSeconds(_lastTimeCompletionTs)).Item1)
            {
                _lastTimeCompletionTs = _player.TsNow.Now;
                ReloadTrader();
            }
        }

        // PORTED_RVA: 0x5b93960
        private void OnExpiringResourceChanged()
        {
            _lastTimeCompletionTs = _player.TsNow.Now;
            ReloadTrader();
        }

        // PORTED_RVA: 0x5b93ab0
        public void SetPurchasedItem(int itemIndex)
        {
            if (!_purchasedItems.Contains(itemIndex))
            {
                _purchasedItems.Add(itemIndex);
                Changed?.Invoke();
            }
        }

        // PORTED_RVA: 0x5b93b9c
        public bool CheckTrade(IEntity player, SingleRewardInfo item)
        {
            if (!CheckTraderInfo())
            {
                return false;
            }
            IInventories inventories = player.Get<CharacterModel>("character").Inventories;
            IInventoryStack stack = MakeStack(item.Id, (int)item.Amount);
            return inventories.StackAmountFreeSpace(stack) >= item.Amount;
        }

        // PORTED_RVA: 0x5b94020
        public bool CheckTrade(IEntity player, SingleRewardInfo item, ValueTuple<string, int>[] stacks)
        {
            if (!CheckTraderInfo())
            {
                return false;
            }
            IInventories inventories = player.Get<CharacterModel>("character").Inventories;
            for (int i = 0; i < stacks.Length; i++)
            {
                if (!inventories.CheckStackAmount(stacks[i].Item1, stacks[i].Item2))
                {
                    return false;
                }
            }
            IInventoryStack stack = MakeStack(item.Id, (int)item.Amount);
            return inventories.StackAmountFreeSpace(stack) >= item.Amount;
        }

        // PORTED_RVA: 0x5b942a0
        // PORTED_RVA: 0x5b94804
        // PORTED_RVA: 0x5b96840
        public void Trade(IEntity player, string recipeId, bool needTakeItems)
        {
            ITraderRecipeDescription recipeDescription = _traderRecipeDescriptionList.FirstOrDefault((ITraderRecipeDescription recipe) => recipe.Id == recipeId);
            if (recipeDescription == null)
            {
                return;
            }
            if (needTakeItems)
            {
                IInventories inventories = player.Get<CharacterModel>("character").Inventories;
                TraderRecipeItemDescription[] priceItems = recipeDescription.PriceItems;
                for (int i = 0; i < priceItems.Length; i++)
                {
                    TraderRecipeItemDescription priceItem = priceItems[i];
                    inventories.RemoveStackAmount(priceItem.StackId, priceItem.Amount);
                }
            }
            recipeDescription.Reward.Award(player, player.Context.Arguments);
            MarkChangedForce();
            if (!string.IsNullOrEmpty(recipeDescription.FirstTradeBoolFlag))
            {
                BoolFlags[recipeDescription.FirstTradeBoolFlag].SetActive(true);
            }
        }

        // PORTED_RVA: 0x5b948b4
        public void AddRecipe(ITraderRecipeDescription traderRecipeDescription, bool callChanged = true)
        {
            _traderRecipeDescriptionList.Add(traderRecipeDescription);
            if (callChanged)
            {
                CallRecipeRewardItemsChanged();
                MarkChanged();
            }
        }

        // PORTED_RVA: 0x5b94ab4
        // PORTED_RVA: 0x5b94bc4
        // PORTED_RVA: 0x5b968ec
        public bool HasRecipe(string recipeId)
        {
            if (_traderRecipeDescriptionList.Count <= 0)
            {
                return false;
            }
            return _traderRecipeDescriptionList.Contains((ITraderRecipeDescription recipe) => recipe.Id == recipeId);
        }

        // PORTED_RVA: 0x5b94bcc
        // PORTED_RVA: 0x5b94d48
        // PORTED_RVA: 0x5b96998
        // PORTED_RVA: 0x5b96c50
        public bool HasReward(string itemId, GameManager manager)
        {
            return _traderRecipeDescriptionList
                .Select((ITraderRecipeDescription traderRecipeDescription) => FactoryManager.Factory.Build<IRewardInfo>(traderRecipeDescription.Reward.Type, manager, traderRecipeDescription.Reward).GetInfo().First())
                .Any((SingleRewardInfo recipeRewardInfo) => recipeRewardInfo.Id == itemId);
        }

        // PORTED_RVA: 0x5b94d50
        // PORTED_RVA: 0x5b94e38
        // PORTED_RVA: 0x5b96c70
        // PORTED_RVA: 0x5b96da4
        public bool HasPrice(string itemId)
        {
            return _traderRecipeDescriptionList.Any((ITraderRecipeDescription recipeDescription) => recipeDescription.PriceItems.Any((TraderRecipeItemDescription recipeItemDescription) => recipeItemDescription.StackId == itemId));
        }

        // PORTED_RVA: 0x5b94e40
        public void ClearTrader()
        {
            _traderRecipeDescriptionList.Clear();
            _purchasedItems.Clear();
            SetTrader(null, _player);
        }

        // PORTED_RVA: 0x5b93a14
        public void ReloadTrader()
        {
            _traderRecipeDescriptionList.Clear();
            _purchasedItems.Clear();
            SetTrader(_trader, _player);
        }

        // PORTED_RVA: 0x5b94fcc
        private void Clear()
        {
            _trader = null;
            RecipeId = null;
        }

        // PORTED_RVA: 0x5b94ed8
        // PORTED_RVA: 0x5b9734c
        // PORTED_RVA: 0x5b97b58
        public async void SetTrader(ITraderDescription trader, IEntity entity, IArguments arguments = null)
        {
            Clear();
            if (trader != null)
            {
                _trader = trader;
                await trader.RecipeReward.AwardAsync(entity, arguments);
                if (trader.ShowLockedRecipes)
                {
                    FillLockedRecipes(trader);
                }
                if (_trader.HasTimer)
                {
                    _expiringTimer = _player.Context.GlobalTimersModelView.GlobalTimers[_trader.ResetGlobalTimerId];
                    if (!_hasTimerSubscription)
                    {
                        _player.Context.GlobalTimersModelView.AddCompletionCallback(_trader.ResetGlobalTimerId, OnExpiringResourceChanged);
                        _hasTimerSubscription = true;
                    }
                }
            }
            TraderDescriptionChanged?.Invoke();
            MarkChanged();
        }

        // PORTED_RVA: 0x5b94ff4
        // PORTED_RVA: 0x5b95714
        // PORTED_RVA: 0x5b96dc4
        private void FillLockedRecipes(ITraderDescription trader)
        {
            List<ITraderRecipeDescription> list = new List<ITraderRecipeDescription>(_traderRecipeDescriptionList.Count);
            foreach (string recipeId in trader.RecipeIds)
            {
                ITraderRecipeDescription recipe = _traderRecipeDescriptionList.Find((ITraderRecipeDescription r) => r.Id == recipeId);
                if (recipe == null)
                {
                    recipe = _references.TraderRecipes[recipeId];
                }
                list.Add(recipe);
            }
            foreach (ITraderRecipeDescription existing in _traderRecipeDescriptionList)
            {
                if (!list.Contains(existing))
                {
                    list.Add(existing);
                }
            }
            _traderRecipeDescriptionList.Clear();
            _traderRecipeDescriptionList.AddRange(list);
        }

        // PORTED_RVA: 0x5b93d54
        public bool CheckTraderInfo()
        {
            if (_trader != null)
            {
                return _traderRecipeDescriptionList.Count > 0;
            }
            return false;
        }

        // PORTED_RVA: 0x5b9571c
        public bool IsRecipeLocked(int itemIndex)
        {
            if (_trader == null || !_trader.ShowLockedRecipes || itemIndex < 0 || itemIndex >= _traderRecipeDescriptionList.Count)
            {
                return false;
            }
            foreach (IRequirement requirement in _trader.GetRecipeRequirements(_traderRecipeDescriptionList[itemIndex].Id))
            {
                if (!requirement.Check(_player, _player.Context.Arguments))
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5b95c3c
        public bool IsRecipePurchased(string recipeId)
        {
            for (int i = 0; i < _traderRecipeDescriptionList.Count; i++)
            {
                if (recipeId == _traderRecipeDescriptionList[i].Id)
                {
                    return _purchasedItems.Contains(i);
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5b93db4
        private IInventoryStack MakeStack(string stackId, int amount)
        {
            InventoryStackDescription description = _references.InventoryStacks[stackId];
            IInventoryStack stack = FactoryManager.Factory.Build<IInventoryStack>(description.Type, stackId, description, new Dictionary<string, object>());
            stack.ChangeAmount(amount);
            return stack;
        }

        // PORTED_RVA: 0x5b9499c
        private void CallRecipeRewardItemsChanged()
        {
            RecipeRewardItemsChanged?.Invoke();
        }

        // PORTED_RVA: 0x5b949b8
        private void MarkChanged()
        {
            CryptoManager.LastChangeTs++;
            CryptoManager.SetDirty();
            Changed?.Invoke();
        }

        // PORTED_RVA: 0x5b9480c
        // PORTED_RVA: 0x5b96758
        // PORTED_RVA: 0x5b967c0
        // PORTED_RVA: 0x5b967c8
        // PORTED_RVA: 0x5b96e70
        // PORTED_RVA: 0x5b97340
        private async void MarkChangedForce()
        {
            await AsyncExtensions.WaitForConditionAsync(() => !GameManager.Instance.CryptoManager.SaveInProgress).ContinueInMainThread();
            CryptoManager.LastChangeTs++;
            CryptoManager.SetForcedSave();
            Changed?.Invoke();
        }

        // PORTED_RVA: 0x5b95d94
        private string[] GetRecipeIdList()
        {
            string[] result = new string[_traderRecipeDescriptionList.Count];
            for (int i = 0; i < result.Length; i++)
            {
                result[i] = _traderRecipeDescriptionList[i].Id;
            }
            return result;
        }

        // PORTED_RVA: 0x5b95ef8
        public TimeSpan GetRemainingTimeSpan(ITsNow tsNow)
        {
            return _expiringTimer.GetActivityInfo().Item2;
        }

        // PORTED_RVA: 0x5b95fa4
        void ISerializableObject.Serialize(ISerializeWriter writer)
        {
            if (_trader == null)
            {
                writer.WriteDictionaryStart();
                writer.WriteDictionaryEnd();
                return;
            }
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("trader", _trader.Id);
            writer.NextValue();
            writer.WriteKeyValue("recipe_id", RecipeId ?? string.Empty);
            writer.NextValue();
            writer.WriteKeyValue("recipe_list", GetRecipeIdList());
            writer.NextValue();
            writer.WriteKeyValue("purchased_items", _purchasedItems.ToArray());
            writer.NextValue();
            writer.WriteKeyValue("bool_flags", BoolFlags);
            if (_trader.HasTimer)
            {
                writer.NextValue();
                writer.WriteKeyValue("last_ts", _lastTimeCompletionTs);
            }
            writer.WriteDictionaryEnd();
        }
    }
}
