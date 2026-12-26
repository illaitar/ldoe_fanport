// PORTED_CLASS: LdoeClient.Models.UserModel
using System;
using System.Collections.Generic;
using System.Text;
using Framework.Legacy.Core.Checksum;
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Resource;
using Framework.Legacy.Resource.Expiring;
using Framework.Legacy.Resource.Limited;
using Framework.Legacy.Resource.Renewable;
using LdoeClient.Models.Battle;
using LdoeClient.Models.Battle.Business;
using LdoeClient.Models.Battle.Death;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.BuilderShop;
using LdoeClient.Models.CumulativePack;
using LdoeClient.Models.DailyGift;
using LdoeClient.Models.DailyShop;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using LdoeClient.Models.Furniture;
using LdoeClient.Models.Gacha;
using LdoeClient.Models.GlobalMap;
using LdoeClient.Models.Inbox;
using LdoeClient.Models.Inventories;
using LdoeClient.Models.RewardsBoxes;
using LdoeClient.Models.Skins;
using LdoeClient.Models.StallSkins;
using LdoeClient.Utils;
using Models.DailyShop;
using Models.Entities;
using Models.Model.ActiveBuffs;
using Models.Model.Analytics;
using Models.Model.BattleDescription;
using Models.Model.BuffDescription;
using Models.Model.Business;
using Models.Model.CharacterDescription;
using Models.Model.ClanDescription;
using Models.Model.DailyGift;
using Models.Model.DailyShop;
using Models.Model.FurnitureDescription;
using Models.Model.Gacha;
using Models.Model.GlobalTimers;
using Models.Model.HybridStorageModel;
using Models.Model.InboxTransferItems;
using Models.Model.Inventories;
using Models.Model.Long;
using Models.Model.MapPoint;
using Models.Model.RequestedClan;
using Models.Model.SkinGroup;
using Models.Model.StallDescription;
using Models.Model.StallSkins;
using Models.Model.Tag;

namespace LdoeClient.Models
{
    public class UserModel : AbstractUserModel, IUserModel, IAbstractUserModel, IListener, IMapPointsGetter
    {
#pragma warning disable 0649
        private Action<string> CreateClanFailed;
#pragma warning restore 0649
        private readonly IUserEntity _entity;
        private readonly IUserTempModel _userTempModel;
        private readonly IBattleDescription _defaultClanBattleDescription;
        private readonly INow _userNow;
        private readonly IInventoriesModel _inventories;
        private readonly IClientTagModel _tagModel;
        private readonly IInboxModel _inboxModel;
        private readonly GlobalMapPlayerModel _globalMapUser;
        private readonly HealthModel _healthModel;
        private readonly IDictionary<string, IDoubleResourceField> _doubleResources = new Dictionary<string, IDoubleResourceField>();
        private readonly IDictionary<string, IResourceField> _resources = new Dictionary<string, IResourceField>();
        private readonly StringField _currentRoomField;
        private readonly IPlayerEntityIndexField _indexField;
        private readonly IInboxTransferItems _inboxTransferItems;
        private readonly IGachasModel _gachasModel;
        private readonly CharacterBuffsModel _buffsModel;
        private readonly ICumulativePackModel _cumulativePackModel;
        private readonly IAppearanceModel _appearanceModel;
        private readonly ISelectedSkinsModel _selectedSkinsModel;
        private readonly LimitedResourceField _hungerField;
        private readonly LimitedResourceField _thirstField;
        private readonly LimitedResourceField _urineLevelField;
        private readonly LimitedResourceField _dirtyLevelField;
        private readonly BusinessModel _businessModel;
        private readonly ExpiringResource _quickRatingLimitResource;
        private readonly RewardsBoxesModel _rewardsBoxesModel;
        private readonly FurnitureCollectionModel _furnitureCollection;
        private string _clanStr;
        private bool _clanCreating;
        private bool _clanDeleting;
        private string _createClanResult;
        private string _deleteClanResult;
        private long _createClanCooldown;
        private readonly StallSkinsModel _stallSkinsModel;
        private readonly SkinsModel _skinsModel;
        private readonly DailyShopModel _dailyShopModel;
        private readonly IDailyGiftModel _dailyGiftModel;
        private readonly BuilderShopModel _builderShopModel;
        private readonly IPlayerUidProvider _playerUidProvider;
        private readonly IDeathModel _deathModel;
        private readonly Framework.Legacy.Core.Collection.IReadOnlyCollection<IGlobalTimerDescription> _globalTimers;
        private readonly AnalyticsResourceHistoryContainer AnalyticsResourceHistoryContainer;

        // PORTED_RVA: 0x894c748
        // PORTED_RVA: 0x894c7e4
        public event Action ClanJoined;

        // PORTED_RVA: 0x894c880
        // PORTED_RVA: 0x894c930
        public event Action<string> DeleteClanFailed;

        // PORTED_RVA: 0x894c9e0
        // PORTED_RVA: 0x894ca7c
        public event Action ClanLeft;

        // PORTED_RVA: 0x894cb18
        // PORTED_RVA: 0x894cbc8
        public event Action<long, long> ExpBonusChanged;

        // PORTED_RVA: 0x894cc78
        // PORTED_RVA: 0x894cd14
        public event Action IndexChanged;

        // PORTED_RVA: 0x89543ec
        public string ClanName => GetString("clan_name");

        // PORTED_RVA: 0x8954434
        public IClientTagModel ClientTagModel => _tagModel;

        // PORTED_RVA: 0x895443c
        public string TagName => _tagModel.Name;

        // PORTED_RVA: 0x89544e0
        public long TagIndex => _tagModel.Index;

        // PORTED_RVA: 0x8954584
        public long TagTs => _entity.TagTs.Value;

        // PORTED_RVA: 0x89546a0
        public long Cooldown => _tagModel.Description.Cooldown;

        // PORTED_RVA: 0x8951bb0
        public bool HasClan => !string.IsNullOrEmpty(_clanStr);

        // PORTED_RVA: 0x89547b8
        public IRequestedClan FieldRequestedClan => _entity.RequestedClan;

        // PORTED_RVA: 0x895485c
        public ILong ClanEnterCooldownTs => _entity.ClanEnterTs;

        // PORTED_RVA: 0x894f9c4
        private ITagModel FieldTag => _entity.Tag;

        // PORTED_RVA: 0x8954900
        public IClanDescription ClanDescription => _entity.ClanInfo.Description;

        // PORTED_RVA: 0x8954a18
        // PORTED_RVA: 0x8954a20
        public long CreateClanCooldown
        {
            get => _createClanCooldown;
            set => _createClanCooldown = value;
        }

        // PORTED_RVA: 0x8954a28
        public string DeleteClanResult
        {
            set => _deleteClanResult = value;
        }

        // PORTED_RVA: 0x8954a38
        public bool ClanCreating => _clanCreating;

        // PORTED_RVA: 0x894fa68
        private ILong ExpBonusField => _entity.ExpBonus;

        // PORTED_RVA: 0x8954a40
        public long ExpBonus => ExpBonusField.Value;

        // PORTED_RVA: 0x8954aec
        public int Port => (int)_entity.Port.Value;

        // PORTED_RVA: 0x8954c0c
        public int Index => (int)_indexField.Value;

        // PORTED_RVA: 0x8954cb4
        public string CurrentRoom => GetString("current_room");

        // PORTED_RVA: 0x8954cfc
        public string Host => GetString("host");

        // PORTED_RVA: 0x8954d44
        public string Token => GetString("token");

        // PORTED_RVA: 0x8954d8c
        public string ClusterId => GetString("current_cluster");

        // PORTED_RVA: 0x8954dd4
        public IModels<IResource> Resources => _entity.Resources;

        // PORTED_RVA: 0x8954e78
        public bool IsResourcesMigrated => Resources["resources_version"].Amount > 0L;

        // PORTED_RVA: 0x8954fc4
        public IHealthModel HealthModel => _healthModel;

        // PORTED_RVA: 0x8954fcc
        public StringField CurrentRoomField => _currentRoomField;

        // PORTED_RVA: 0x8954fd4
        public IGlobalMapUserModel GlobalMapUserModel => _globalMapUser;

        // PORTED_RVA: 0x8954fdc
        public IInboxModel Inbox => _inboxModel;

        // PORTED_RVA: 0x8954fe4
        public bool IsQuickRatingQuestActive
        {
            get
            {
                if (_entity.QuickRatingGroup.IsActive)
                {
                    return false;
                }

                if (_userTempModel.QuickRatingIsActive)
                {
                    return false;
                }

                if (_entity.IsQuickRatingAvailable.Value)
                {
                    return false;
                }

                if (_userNow.Get < _entity.QuickRatingCooldownTs.Value)
                {
                    return false;
                }

                return _quickRatingLimitResource.Amount < _quickRatingLimitResource.Description.Maximum;
            }
        }

        // PORTED_RVA: 0x8955478
        public IInboxTransferItems InboxTransferItems => _inboxTransferItems;

        // PORTED_RVA: 0x8955480
        public IGachasModel GachasModel => _gachasModel;

        // PORTED_RVA: 0x8955488
        public CharacterBuffsModel BuffsModel => _buffsModel;

        // PORTED_RVA: 0x8955490
        public ICumulativePackModel CumulativePackModel => _cumulativePackModel;

        // PORTED_RVA: 0x8955498
        public IAppearanceModel AppearanceModel => _appearanceModel;

        // PORTED_RVA: 0x89554a0
        public ISelectedSkinsModel SelectedSkinsModel => _selectedSkinsModel;

        // PORTED_RVA: 0x89554a8
        public IModels<IMapPoint> MapPoints => _entity.MapPoints;

        // PORTED_RVA: 0x895554c
        public bool IsBattleTagExist => !string.IsNullOrEmpty(_tagModel.Name) && !_entity.SettingTag.Value;

        // PORTED_RVA: 0x8955700
        public bool IsJoinedToRoom => CurrentRoom != null;

        // PORTED_RVA: 0x8955718
        public IInventoriesModel Inventories => _inventories;

        // PORTED_RVA: 0x8955720
        public bool PlayerDiedInSyncLocation => _deathModel.HasReason;

        // PORTED_RVA: 0x89557c4
        public LimitedResourceField HungerField => _hungerField;

        // PORTED_RVA: 0x89557cc
        public LimitedResourceField ThirstField => _thirstField;

        // PORTED_RVA: 0x89557d4
        public LimitedResourceField UrineLevelField => _urineLevelField;

        // PORTED_RVA: 0x89557dc
        public IBusinessModel BusinessModel => _businessModel;

        // PORTED_RVA: 0x89557e4
        public IStallSkinsModel StallSkinsModel => _stallSkinsModel;

        // PORTED_RVA: 0x89557ec
        public ISkinsModel SkinsModel => _skinsModel;

        // PORTED_RVA: 0x89557f4
        public IRewardsBoxesModel RewardsBoxesModel => _rewardsBoxesModel;

        // PORTED_RVA: 0x89557fc
        public IDailyShopModel DailyShopModel => _dailyShopModel;

        // PORTED_RVA: 0x8955804
        public IDailyGiftModel DailyGiftModel => _dailyGiftModel;

        // PORTED_RVA: 0x895580c
        public IFurnitureCollectionModel FurnitureCollection => _furnitureCollection;

        // PORTED_RVA: 0x8955814
        public IBuilderShopModel BuilderShopModel => _builderShopModel;

        // PORTED_RVA: 0x895581c
        public ITagModel ApartmentOwnerTag => _entity.ApartmentOwnerTag;

        // PORTED_RVA: 0x89558c0
        public IDeathModel DeathModel => _deathModel;

        // PORTED_RVA: 0x89558c8
        public HybridStorageModel HybridStorageModel { get; }

        // PORTED_RVA: 0x89558d0
        public Framework.Legacy.Core.Collection.IReadOnlyCollection<IGlobalTimerDescription> GlobalTimers => _globalTimers;

        // PORTED_RVA: 0x89558d8
        public string ClanId => _clanStr;

        // PORTED_RVA: 0x89558e0
        public int ClanExitCountWithoutPenalty => _entity.ClanExitCountWithoutPenalty.Value;

        // PORTED_RVA: 0x894cdb0
        public UserModel(IPredictionUpdater<IUserEntity> updater, IUserTempModel userTempModel, IBattleDescription defaultClanBattleDescription, ITickModel tickModel, INow userNow, IPlayerUidProvider playerUidProvider)
        {
            _entity = updater.Entity;
            _userTempModel = userTempModel;
            _defaultClanBattleDescription = defaultClanBattleDescription;
            _userNow = userNow;
            _playerUidProvider = playerUidProvider;
            _tagModel = new TagModel(FieldTag);
            _inboxModel = new InboxModel(_entity.Inbox, tickModel, userNow);
            _clanDeleting = _userTempModel.FieldClanDeleting;
            _clanCreating = _userTempModel.FieldClanCreating;
            ExpBonusField.ValueChanged += OnExpBonusChanged;
            _currentRoomField = new StringField(updater, _entity.Strings["current_room"]);
            _indexField = new PlayerEntityIndexField(updater, _entity.Index);
            ICharacterDescription battleCharacter = _entity.Context.References.Get<ICharacterDescription>("characters")["battle_character"];
            _healthModel = new UserHealthModel(_entity, battleCharacter, new ResourceField(updater, _entity.Health), _userTempModel.MaxHealth);
            _hungerField = new LimitedResourceField(updater, _entity.Hunger as LimitedResource);
            _thirstField = new LimitedResourceField(updater, _entity.Thirst as LimitedResource);
            _urineLevelField = new LimitedResourceField(updater, _entity.UrineLevel as LimitedResource);
            _dirtyLevelField = new LimitedResourceField(updater, _entity.DirtyLevel as LimitedResource);
            _globalMapUser = new GlobalMapPlayerModel(updater, _tagModel);
            FillResources(updater);
            _inboxTransferItems = _entity.Get<IInboxTransferItems>("inbox_transfer");
            _gachasModel = new GachasModel(updater, _entity.Get<IModels<IGacha>>("gachas"), tickModel, userNow);
            _buffsModel = new CharacterBuffsModel(_userTempModel.GetField<IActiveBuffs>("active_buffs"), _entity.Context.References.Get<IBuffDescription>("buffs"));
            _cumulativePackModel = new CumulativePackModel(updater);
            _appearanceModel = new AppearanceModel(updater, _entity.Appearance);
            _selectedSkinsModel = new SelectedSkinsModel(updater, _entity.Skins);
            _skinsModel = new SkinsModel(updater, _entity.UnlockedSkins, _entity.Skins, _entity.Context.References.Get<ISkinGroupDescription>("skins"));
            IBusinessDescription businessDescription = _entity.Context.References.Get<IBusinessDescription>("businesses")[0];
            _businessModel = new BusinessModel(updater, updater.Entity.Business, businessDescription);
            _inventories = new InventoriesModel(updater.Entity.Id, updater, updater.Entity.Get<IInventories>("inventories"), LogChannel.SER_MODEL, _businessModel.BusinessGradeChecker);
            _quickRatingLimitResource = _entity.Resources.Get<ExpiringResource>("quick_rating_limit");
            Framework.Legacy.Core.Collection.IReadOnlyCollection<IStallSkinDescription> stallSkins = _entity.Context.References.Get<IStallSkinDescription>("stall_skins");
            IStallDescription defaultStall = _entity.Context.References.Get<IStallDescription>("stalls")["0"];
            _stallSkinsModel = new StallSkinsModel(_entity.StallSkins, stallSkins, defaultStall.DefaultSkin);
            _rewardsBoxesModel = new RewardsBoxesModel(updater, _entity.RewardsBoxes, tickModel, userNow);
            _dailyShopModel = new DailyShopModel(updater, _entity.DailyShop, _entity.DailyShopPeriod, _userTempModel.CurrentDailyShopModel, _entity.UnlockedSkins, userNow);
            _dailyGiftModel = new DailyGiftModel(_entity.DailyGift, _userTempModel.DailyGiftSeed, _entity.Business, userNow);
            _furnitureCollection = new FurnitureCollectionModel(_entity.Furniture, _entity.Context.References.Get<IFurnitureDescription>("furniture"));
            _builderShopModel = new BuilderShopModel(updater, _entity.BuilderShop);
            _deathModel = new DeathModel(_entity.DeathReason, _entity.KillerName);
            HybridStorageModel = _entity.HybridStorageModel;
            AnalyticsResourceHistoryContainer = _entity.AnalyticsResourceHistoryContainer;
            _globalTimers = _entity.Context.References.Get<IGlobalTimerDescription>("global_timers");
        }

        // PORTED_RVA: 0x8950cdc
        private void SetPlayerUid()
        {
            IDailyShopDescription dailyShop = _entity.Context.References.Get<IDailyShopDescription>("daily_shop")["0"];
            Crc32 crc = new Crc32();
            long uidHash = crc.Compute(Encoding.UTF8.GetBytes(_playerUidProvider.PlayerUid));
            _dailyShopModel.SetUtils(new DailyShopUtils(dailyShop, uidHash));
            IDailyGiftDescription dailyGift = _entity.Context.References.Get<IDailyGiftDescription>("daily_gifts")["0"];
            _dailyGiftModel.SetUtils(new DailyGiftUtils(dailyGift, uidHash));
        }

        // PORTED_RVA: 0x894fb0c
        private void FillResources(IUpdater<IUserEntity> updater)
        {
            IModels<IResource> resources = _entity.Resources;
            foreach (string key in resources.Keys)
            {
                IResource resource = resources[key];
                IResourceField field = resource.Description.Type == "renewable"
                    ? (IResourceField)new RenewableResourceField(updater, (RenewableResource)resource)
                    : new ResourceField(updater, resource);
                _resources.Add(key, field);
            }
        }

        // PORTED_RVA: 0x8951380
        private void OnExpBonusChanged(ILong model, long oldValue, long newValue)
        {
            ExpBonusChanged?.Invoke(oldValue, newValue);
        }

        // PORTED_RVA: 0x89513a8
        public override void Whole(bool isFirstWhole)
        {
            if (isFirstWhole)
            {
                _clanStr = GetString("clan");
                SetPlayerUid();
            }
            else
            {
                _inboxModel.Rebuild();
            }

            base.Whole(isFirstWhole);
        }

        // PORTED_RVA: 0x895163c
        public void AfterUpdate()
        {
            CheckClan();
            CheckClanCreating();
            CheckClanDeleting();
        }

        // PORTED_RVA: 0x895165c
        private void CheckClan()
        {
            string clan = GetString("clan");
            if (_userTempModel.FieldClanDeleting || _userTempModel.FieldClanCreating || clan == _clanStr)
            {
                return;
            }

            _clanStr = clan;
            if (!string.IsNullOrEmpty(_clanStr))
            {
                ClientLogger.LogFormat("UM.CheckClan ClanJoined old: {0} new: {1}", _clanStr, clan);
                ClanJoined?.Invoke();
            }
            else
            {
                ClientLogger.LogFormat("UM.CheckClan ClanLeaved old: {0} new: {1}", _clanStr, clan);
                ClanLeft?.Invoke();
            }
        }

        // PORTED_RVA: 0x8951954
        private void CheckClanCreating()
        {
            bool fieldClanCreating = _userTempModel.FieldClanCreating;
            if (string.IsNullOrEmpty(_clanStr) && !fieldClanCreating && _clanCreating && CreateClanFailed != null)
            {
                CreateClanFailed.Invoke(_createClanResult);
                _createClanResult = string.Empty;
            }

            _clanCreating = fieldClanCreating;
        }

        // PORTED_RVA: 0x8951a68
        private void CheckClanDeleting()
        {
            bool fieldClanDeleting = _userTempModel.FieldClanDeleting;
            if (!string.IsNullOrEmpty(_clanStr) && !fieldClanDeleting && _clanDeleting && DeleteClanFailed != null && _deleteClanResult != "ok")
            {
                DeleteClanFailed.Invoke(_deleteClanResult);
                _deleteClanResult = string.Empty;
            }

            _clanDeleting = fieldClanDeleting;
        }

        // PORTED_RVA: 0x8951bd0
        public bool ValidateName(string inputFieldText)
        {
            return _tagModel.Description.NameValidation.Validate(inputFieldText);
        }

        // PORTED_RVA: 0x8951d68
        public bool IsPlayer(string name, long index)
        {
            return _tagModel.Name == name && _tagModel.Index == index;
        }

        // PORTED_RVA: 0x89514a0
        public string GetString(string value)
        {
            return _entity.Strings[value].Value;
        }

        // PORTED_RVA: 0x8951ea4
        public IInventoryModel GetInventory(string inventoryId)
        {
            return _inventories.GetInventory(inventoryId);
        }

        // PORTED_RVA: 0x8951f50
        public void AddListener()
        {
            _tagModel.AddListener();
            _globalMapUser.AddListener();
            _healthModel.AddListeners();
            _currentRoomField.AddListener();
            _indexField.AddListener();
            _indexField.ValueChanged += OnIndexChange;
            _buffsModel.AddListener();
            _hungerField.AddListener();
            _thirstField.AddListener();
            _urineLevelField.AddListener();
            _dirtyLevelField.AddListener();
            foreach (IDoubleResourceField doubleResource in _doubleResources.Values)
            {
                doubleResource.AddListener();
            }

            foreach (IResourceField resource in _resources.Values)
            {
                resource.AddListener();
            }

            _appearanceModel.AddListener();
            _inventories.Init();
            _businessModel.AddListener();
            _stallSkinsModel.AddListeners();
            _skinsModel.AddListeners();
            _rewardsBoxesModel.AddListeners();
            _dailyShopModel.AddListener();
            _dailyGiftModel.AddListener();
            _furnitureCollection.AddListeners();
            _builderShopModel.AddListeners();
        }

        // PORTED_RVA: 0x8953180
        public void RemoveListener()
        {
            _tagModel.RemoveListener();
            _globalMapUser.RemoveListener();
            _healthModel.RemoveListeners();
            _currentRoomField.RemoveListener();
            _indexField.RemoveListener();
            _indexField.ValueChanged -= OnIndexChange;
            _buffsModel.RemoveListener();
            _hungerField.RemoveListener();
            _thirstField.RemoveListener();
            _urineLevelField.RemoveListener();
            _dirtyLevelField.RemoveListener();
            foreach (IDoubleResourceField doubleResource in _doubleResources.Values)
            {
                doubleResource.RemoveListener();
            }

            foreach (IResourceField resource in _resources.Values)
            {
                resource.RemoveListener();
            }

            _appearanceModel.RemoveListener();
            _inventories.Dispose();
            _businessModel.RemoveListener();
            _stallSkinsModel.RemoveListeners();
            _skinsModel.RemoveListeners();
            _rewardsBoxesModel.RemoveListeners();
            _dailyShopModel.RemoveListener();
            _dailyGiftModel.RemoveListener();
            _furnitureCollection.RemoveListeners();
            _builderShopModel.RemoveListeners();
        }

        // PORTED_RVA: 0x89543d0
        private void OnIndexChange(string entityid, long oldvalue, long newvalue)
        {
            IndexChanged?.Invoke();
        }

        // PORTED_RVA: 0x6907748
        public T GetResourceField<T>(string id) where T : IResourceField
        {
            return (T)_resources[id];
        }
    }
}
