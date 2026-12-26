// PORTED_CLASS: LdoeClient.Models.Battle.Entities.PlayerEntityModel
#pragma warning disable 0414
using System.Linq;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Resource;
using Framework.Legacy.Ecs.Timers;
using Framework.Legacy.Resource.Expiring;
using Framework.Legacy.Resource.Limited;
using LdoeClient.Models.Battle.Bikes;
using LdoeClient.Models.Battle.Business;
using LdoeClient.Models.Battle.Death;
using LdoeClient.Models.Battle.Entities.Components;
using LdoeClient.Models.Battle.Entities.Storage;
using LdoeClient.Models.Battle.ItemsCollection;
using LdoeClient.Models.Battle.RentingOut;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Craft;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using LdoeClient.Models.Furniture;
using LdoeClient.Models.Inventories;
using LdoeClient.Models.Skins;
using LdoeClient.Models.SpellSlot;
using LdoeClient.Models.Squad;
using LdoeClient.Utils;
using Models.Entities;
using Models.InventoryInfoAgent;
using Models.Model.ActiveBuffs;
using Models.Model.Autopass.AutopassLocationDescription;
using Models.Model.BattleQuickRating;
using Models.Model.BikesSettingsDescription;
using Models.Model.BoolModel;
using Models.Model.BuffDescription;
using Models.Model.Business;
using Models.Model.CharacterDescription;
using Models.Model.ClanRank;
using Models.Model.FurnitureDescription;
using Models.Model.GatheringTool;
using Models.Model.HidingZoneInfo;
using Models.Model.Long;
using Models.Model.PvpSettingsDescription;
using Models.Model.RentalPlanDescription;
using Models.Model.RentedStoragesSettingsDescription;
using Models.Model.SkinGroup;
using Models.Model.Spells;
using Models.Model.SpellTarget;
using Models.Model.StringSetModel;
using Models.Model.UnlockedSkins;
using Models.Model.WorkbenchSlot;
using Models.SpellCastController;

namespace LdoeClient.Models.Battle.Entities
{
    public class PlayerEntityModel : IPlayerEntityModel, IBattleCharacterEntityModel, ISpellCastEntityModel, INavEntityModel, IHealthBattleEntityModel, IMovedEntityModel, IBattleEntityModel
    {
        private readonly int _clientId;
        private readonly IUpdater<IBattleCharacterEntity> _updater;
        private readonly IBattleCharacterEntity _entity;
        private readonly IMoveModel _moveModel;
        private readonly IHealthModel _healthModel;
        private readonly INavModel _navModel;
        private readonly ISelectedSpellField _selectedSpellField;
        private readonly ISpellTarget _spellTarget;
        private readonly ISpellSlotsModel _slots;
        private readonly IStunModel _stunModel;
        private readonly ITimeEffectsModel _timeEffectsModel;
        private readonly IBubbleModel _bubbleModel;
        private readonly IInventoriesModel _inventories;
        private readonly ISpeedModel _speedModel;
        private readonly ILongField _maxHealth;
        private readonly ILongField _maxHealthRadiationModifier;
        private readonly IAppearanceModel _appearanceModel;
        private readonly ISelectedSkinsModel _selectedSkinsModel;
        private readonly ILongField _inputIndex;
        private readonly ILongField _radArmor;
        private readonly ILongField _armor;
        private readonly ILongField _weaponBreakTime;
        private readonly ILongField _toolBreakTime;
        private readonly IDoubleResourceField _speedIncreaseModifierField;
        private readonly IDoubleResourceField _speedDecreaseModifierField;
        private readonly IInventoryItemsModelField _gatheredItems;
        private readonly IInventoryItemsModelField _lostItems;
        private readonly ISpells _spells;
        private readonly PlayerUpdater<IBattleCharacterEntity> _playerUpdater;
        private readonly IResource _coins;
        private readonly LongField _inboxVersion;
        private readonly IIntField _radiationBackgroundLevel;
        private readonly CharacterBuffsModel _buffsModel;
        private readonly ILong _cumulativePackPoints;
        private readonly InfoAgentsComponent _infoAgentsComponent;
        private readonly ItemsCollectionModels _itemsCollectionModels;
        private readonly StorageModel _storage;
        private readonly IStealthStateModel _stealthStateModel;
        private readonly SlotWorkbenchesModel _slotWorkbenchesModel;
        private readonly WorkbenchSlotsModel _workbenchSlotsModel;
        private readonly IWorkbenchSlotsComponent _workbenchSlotsComponent;
        private readonly BusinessModel _businessModel;
        private readonly BusinessMinimapModel _businessMinimapModel;
        private readonly LimitedResourceField _hungerField;
        private readonly LimitedResourceField _thirstField;
        private readonly LimitedResourceField _urineLevelField;
        private readonly LimitedResourceField _overdoseLevelField;
        private readonly LimitedResourceField _dirtyLevelField;
        private readonly CraftRecipesModel _craftRecipes;
        private readonly IResourceFieldsModel _resourceModel;
        private readonly SquadLocationsModel _squadLocations;
        private readonly AfkModel _afkModel;
        private readonly IBoolField _isQuickRatingQuestActiveField;
        private readonly IBikeSkinsModel _bikeSkins;
        private readonly SkinsModel _skinsModel;
        private readonly BikeBusinessMinimapModel _bikeBusinessMinimapModel;
        private readonly IBoolField _chatMode;
        private readonly IBoolField _isApartmentLiked;
        private readonly IBoolField _isApartmentLooted;
        private readonly RentingOutBusinessModel _rentingOutBusiness;
        private readonly IExpiringResourceField _lootedFurniture;
        private readonly IIntField _useFurnitureEntityIndexField;
        private readonly LongField _delayedLeaveTs;
        private readonly IDeathModel _deathModel;
        private readonly FurnitureCollectionModel _furnitureCollection;
        private readonly IField<long> _invisibleBlockTsField;
        private readonly InvisibleModel _invisibleModel;
        private readonly PvpMinimapBusinessModel _pvpMinimapBusinessModel;

        // PORTED_RVA: 0x8a3f16c
        public IBattleCharacterEntity Entity
        {
            get
            {
                return _entity;
            }
        }

        // PORTED_RVA: 0x8a4636c
        public IUpdater<IBattleCharacterEntity> Updater
        {
            get
            {
                return _updater;
            }
        }

        // PORTED_RVA: 0x8a46374
        public string Id
        {
            get
            {
                return _entity.Id;
            }
        }

        // PORTED_RVA: 0x8a43c54
        public ICharacterDescription CharacterDescription
        {
            get
            {
                return _entity.Character.Value;
            }
        }

        // PORTED_RVA: 0x8a46414
        public IEntityDescription Description
        {
            get
            {
                return _entity.Description;
            }
        }

        // PORTED_RVA: 0x8a464b4
        public IEntity EntityForBehavior
        {
            get
            {
                return _entity;
            }
        }

        // PORTED_RVA: 0x8a464bc
        public IInventoriesModel Inventories
        {
            get
            {
                return _inventories;
            }
        }

        // PORTED_RVA: 0x8a464c4
        public INavModel NavModel
        {
            get
            {
                return _navModel;
            }
        }

        // PORTED_RVA: 0x8a464cc
        public IMoveModel MoveModel
        {
            get
            {
                return _moveModel;
            }
        }

        // PORTED_RVA: 0x8a464d4
        public IHealthModel HealthModel
        {
            get
            {
                return _healthModel;
            }
        }

        // PORTED_RVA: 0x8a464dc
        public ISelectedSpellField SelectedSpellField
        {
            get
            {
                return _selectedSpellField;
            }
        }

        // PORTED_RVA: 0x8a464e4
        public ISpellTarget SpellTarget
        {
            get
            {
                return _spellTarget;
            }
        }

        // PORTED_RVA: 0x8a464ec
        public ISpellSlotsModel Slots
        {
            get
            {
                return _slots;
            }
        }

        // PORTED_RVA: 0x8a464f4
        public IStunModel StunModel
        {
            get
            {
                return _stunModel;
            }
        }

        // PORTED_RVA: 0x8a464fc
        public ITimeEffectsModel TimeEffectsModel
        {
            get
            {
                return _timeEffectsModel;
            }
        }

        // PORTED_RVA: 0x8a46504
        public ISpellCastController SpellCastController
        {
            get
            {
                return _entity.SpellCastController.Value;
            }
        }

        // PORTED_RVA: 0x8a4661c
        public IBubbleModel BubbleModel
        {
            get
            {
                return _bubbleModel;
            }
        }

        // PORTED_RVA: 0x8a46624
        public ISpeedModel SpeedModel
        {
            get
            {
                return _speedModel;
            }
        }

        // PORTED_RVA: 0x8a4662c
        public long LastChatTs
        {
            get
            {
                return _entity.LastChatTs.Value;
            }
        }

        // PORTED_RVA: 0x8a46744
        public ILongField MaxHealth
        {
            get
            {
                return _maxHealth;
            }
        }

        // PORTED_RVA: 0x8a4674c
        public ILongField MaxHealthRadiationModifier
        {
            get
            {
                return _maxHealthRadiationModifier;
            }
        }

        // PORTED_RVA: 0x8a46754
        public IAppearanceModel AppearanceModel
        {
            get
            {
                return _appearanceModel;
            }
        }

        // PORTED_RVA: 0x8a4675c
        public ISelectedSkinsModel SelectedSkinsModel
        {
            get
            {
                return _selectedSkinsModel;
            }
        }

        // PORTED_RVA: 0x8a46764
        public IModels<IUnlockedSkins> UnlockedSkins
        {
            get
            {
                return _entity.UnlockedSkins;
            }
        }

        // PORTED_RVA: 0x8a46808
        public ILongField InputIndex
        {
            get
            {
                return _inputIndex;
            }
        }

        // PORTED_RVA: 0x8a46810
        public ILongField RadArmor
        {
            get
            {
                return _radArmor;
            }
        }

        // PORTED_RVA: 0x8a46818
        public ILongField Armor
        {
            get
            {
                return _armor;
            }
        }

        // PORTED_RVA: 0x8a46820
        public ILongField WeaponBreakTime
        {
            get
            {
                return _weaponBreakTime;
            }
        }

        // PORTED_RVA: 0x8a46828
        public ILongField ToolBreakTime
        {
            get
            {
                return _toolBreakTime;
            }
        }

        // PORTED_RVA: 0x8a46830
        public IDoubleResourceField SpeedIncreaseModifierField
        {
            get
            {
                return _speedIncreaseModifierField;
            }
        }

        // PORTED_RVA: 0x8a46838
        public IDoubleResourceField SpeedDecreaseModifierField
        {
            get
            {
                return _speedDecreaseModifierField;
            }
        }

        // PORTED_RVA: 0x8a46840
        public IInventoryItemsModelField GatheredItems
        {
            get
            {
                return _gatheredItems;
            }
        }

        // PORTED_RVA: 0x8a46848
        public IInventoryItemsModelField LostItems
        {
            get
            {
                return _lostItems;
            }
        }

        // PORTED_RVA: 0x8a46850
        public IInventoryInfoAgent InventoryInfoAgent
        {
            get
            {
                return _infoAgentsComponent.GetInventoryInfoAgent(_inventories.GetInventory("backpack").Description.InfoAgentField);
            }
        }

        // PORTED_RVA: 0x8a46a18
        public ISpells Spells
        {
            get
            {
                return _spells;
            }
        }

        // PORTED_RVA: 0x8a46a20
        public long Coins
        {
            get
            {
                return _coins.Amount;
            }
        }

        // PORTED_RVA: 0x8a46ac4
        public LongField InboxVersion
        {
            get
            {
                return _inboxVersion;
            }
        }

        // PORTED_RVA: 0x8a46acc
        public IIntField RadiationBackgroundLevel
        {
            get
            {
                return _radiationBackgroundLevel;
            }
        }

        // PORTED_RVA: 0x8a46ad4
        public CharacterBuffsModel BuffsModel
        {
            get
            {
                return _buffsModel;
            }
        }

        // PORTED_RVA: 0x8a46adc
        public long CumulativePackPoints
        {
            get
            {
                return _cumulativePackPoints.Value;
            }
        }

        // PORTED_RVA: 0x8a46b80
        public IModels<IResource> Resources
        {
            get
            {
                return _entity.Get<IModels<IResource>>("resources");
            }
        }

        // PORTED_RVA: 0x8a46c54
        public bool IsMetro
        {
            get
            {
                return _entity.Get<IBoolModel>("is_metro").Value;
            }
        }

        // PORTED_RVA: 0x8a46da0
        public bool IsApartmentOwner
        {
            get
            {
                return _entity.Get<IBoolModel>("is_apartment_owner").Value;
            }
        }

        // PORTED_RVA: 0x8a46eec
        public IStealthStateModel StealthStateModel
        {
            get
            {
                return _stealthStateModel;
            }
        }

        // PORTED_RVA: 0x8a46ef4
        public IInvisibleModel InvisibleModel
        {
            get
            {
                return _invisibleModel;
            }
        }

        // PORTED_RVA: 0x8a46efc
        public ISetInvisibleModel SetInvisibleModel
        {
            get
            {
                return _invisibleModel;
            }
        }

        // PORTED_RVA: 0x8a46f04
        public ISlotWorkbenchesModel SlotWorkbenchesModel
        {
            get
            {
                return _slotWorkbenchesModel;
            }
        }

        // PORTED_RVA: 0x8a46f0c
        public IBusinessModel BusinessModel
        {
            get
            {
                return _businessModel;
            }
        }

        // PORTED_RVA: 0x8a46f14
        public IBusinessMinimapModel BusinessMinimapModel
        {
            get
            {
                return _businessMinimapModel;
            }
        }

        // PORTED_RVA: 0x8a46f1c
        public IWorkbenchSlotsModel WorkbenchSlotsModel
        {
            get
            {
                return _workbenchSlotsModel;
            }
        }

        // PORTED_RVA: 0x8a46f24
        public IWorkbenchSlotsComponent WorkbenchSlotsComponent
        {
            get
            {
                return _workbenchSlotsComponent;
            }
        }

        // PORTED_RVA: 0x8a46f2c
        public LimitedResourceField HungerField
        {
            get
            {
                return _hungerField;
            }
        }

        // PORTED_RVA: 0x8a46f34
        public LimitedResourceField ThirstField
        {
            get
            {
                return _thirstField;
            }
        }

        // PORTED_RVA: 0x8a46f3c
        public LimitedResourceField UrineLevelField
        {
            get
            {
                return _urineLevelField;
            }
        }

        // PORTED_RVA: 0x8a46f44
        public LimitedResourceField OverdoseLevelField
        {
            get
            {
                return _overdoseLevelField;
            }
        }

        // PORTED_RVA: 0x8a46f4c
        public LimitedResourceField DirtyLevelField
        {
            get
            {
                return _dirtyLevelField;
            }
        }

        // PORTED_RVA: 0x8a46f54
        public IStorageModel Storage
        {
            get
            {
                return _storage;
            }
        }

        // PORTED_RVA: 0x8a46f5c
        public ICraftRecipesModel CraftRecipes
        {
            get
            {
                return _craftRecipes;
            }
        }

        // PORTED_RVA: 0x8a46f64
        public IResourceFieldsModel ResourceModel
        {
            get
            {
                return _resourceModel;
            }
        }

        // PORTED_RVA: 0x8a46f6c
        public IStringSetModel CurrentLikes
        {
            get
            {
                return _entity.LikedStalls;
            }
        }

        // PORTED_RVA: 0x8a47010
        public IStringSetModel CurrentViews
        {
            get
            {
                return _entity.ViewedStalls;
            }
        }

        // PORTED_RVA: 0x8a470b4
        public IClanRankDescription ClanRank
        {
            get
            {
                return _entity.ClanRank.Value;
            }
        }

        // PORTED_RVA: 0x8a471d0
        public IBattleQuickRating BattleQuickRating
        {
            get
            {
                return _entity.BattleQuickRating;
            }
        }

        // PORTED_RVA: 0x8a47274
        public IBoolField IsQuickRatingQuestActive
        {
            get
            {
                return _isQuickRatingQuestActiveField;
            }
        }

        // PORTED_RVA: 0x8a4727c
        public ISquadLocationsModel SquadLocations
        {
            get
            {
                return _squadLocations;
            }
        }

        // PORTED_RVA: 0x8a47284
        public AfkModel AfkModel
        {
            get
            {
                return _afkModel;
            }
        }

        // PORTED_RVA: 0x8a4728c
        public IBikeSkinsModel BikeSkins
        {
            get
            {
                return _bikeSkins;
            }
        }

        // PORTED_RVA: 0x8a47294
        public IBoolField ChatMode
        {
            get
            {
                return _chatMode;
            }
        }

        // PORTED_RVA: 0x8a4729c
        public IBoolField IsApartmentLiked
        {
            get
            {
                return _isApartmentLiked;
            }
        }

        // PORTED_RVA: 0x8a472a4
        public IBoolField IsApartmentLooted
        {
            get
            {
                return _isApartmentLooted;
            }
        }

        // PORTED_RVA: 0x8a472ac
        public IExpiringResourceField LootedFurniture
        {
            get
            {
                return _lootedFurniture;
            }
        }

        // PORTED_RVA: 0x8a472b4
        public IIntField UseFurnitureEntityIndexField
        {
            get
            {
                return _useFurnitureEntityIndexField;
            }
        }

        // PORTED_RVA: 0x8a472bc
        public IField<long> InvisibleBlockTsField
        {
            get
            {
                return _invisibleBlockTsField;
            }
        }

        // PORTED_RVA: 0x8a472c4
        public ILongField DelayedLeaveTs
        {
            get
            {
                return _delayedLeaveTs;
            }
        }

        // PORTED_RVA: 0x8a472cc
        public IDeathModel DeathModel
        {
            get
            {
                return _deathModel;
            }
        }

        // PORTED_RVA: 0x8a472d4
        public IFurnitureCollectionModel FurnitureCollection
        {
            get
            {
                return _furnitureCollection;
            }
        }

        // PORTED_RVA: 0x8a3f174
        public PlayerEntityModel(int clientId, IUpdater<IBattleCharacterEntity> updater, INow now, ITimers updateTimers, LogChannel logChannel)
        {
            _updater = updater;
            _clientId = clientId;
            _entity = updater.Entity;
            _spellTarget = _entity.SpellTarget;
            TransformPositionField positionField = new TransformPositionField(updater, _entity.Transform);
            TransformRotationField rotationField = new TransformRotationField(updater, _entity.Transform);
            _moveModel = new MoveModel(positionField, rotationField);
            IntField navCellField = new IntField(updater, _entity.NavCell);
            ByteField navNodeField = new ByteField(updater, _entity.NavNode);
            _navModel = new NavModel(navCellField, navNodeField);
            _slots = new SpellSlotsModel(updater, _entity.SpellSlots);
            _selectedSpellField = new SelectedSpellField(updater, _entity.SelectedSpell);
            ByteField stunnedField = new ByteField(updater, _entity.Stunned);
            ByteField stunImmuneField = new ByteField(updater, _entity.StunImmune);
            _stunModel = new StunModel(stunnedField, stunImmuneField);
            _timeEffectsModel = new TimeEffectsModel(_entity.TimeEffects);
            _bubbleModel = new BubbleModel(updater, _entity.Bubble, updateTimers, now);
            _speedModel = new SpeedModel(_entity, CharacterDescription);
            _maxHealth = new LongField(updater, _entity.MaxHealth);
            _maxHealthRadiationModifier = new LongField(updater, _entity.MaxHealthRadiationModifier);
            ResourceField healthField = new ResourceField(updater, _entity.Health);
            _healthModel = new CharacterHealthModel(
                _entity,
                CharacterDescription,
                healthField,
                _entity.HealthHistory,
                _timeEffectsModel,
                _maxHealth,
                _maxHealthRadiationModifier,
                now);
            _appearanceModel = new AppearanceModel(updater, _entity.Appearance);
            _selectedSkinsModel = new SelectedSkinsModel(updater, _entity.Skins);
            _inputIndex = new LongField(updater, _entity.InputIndex);
            _radArmor = new LongField(updater, _entity.RadArmor);
            _armor = new LongField(updater, _entity.Armor);
            _weaponBreakTime = new LongField(updater, _entity.WeaponBrokeTs);
            _toolBreakTime = new LongField(updater, _entity.ToolBrokeTs);
            _speedIncreaseModifierField = new DoubleResourceField(updater, updater.Entity.SpeedIncModifier);
            _speedDecreaseModifierField = new DoubleResourceField(updater, updater.Entity.SpeedDecModifier);
            _gatheredItems = new InventoryItemsModelField(updater, updater.Entity.GatheredItems);
            _lostItems = new InventoryItemsModelField(updater, updater.Entity.LostItems);
            _inboxVersion = new LongField(updater, _entity.InboxVersion);
            _radiationBackgroundLevel = new IntField(updater, _entity.RadiationBackgroundLevel);
            _spells = _entity.Spells;
            _playerUpdater = updater as PlayerUpdater<IBattleCharacterEntity>;
            _infoAgentsComponent = new InfoAgentsComponent(_entity.Id, _entity.Inventories, _entity.InventoryInfoAgents, CharacterDescription);
            _infoAgentsComponent.Init();
            _coins = updater.Entity.Resources["sync_coins"];
            _businessMinimapModel = new BusinessMinimapModel();
            _buffsModel = new CharacterBuffsModel(
                updater.Entity.Get<IActiveBuffs>("buffs"),
                _entity.Context.References.Get<IBuffDescription>("buffs"));
            _cumulativePackPoints = _entity.CumulativePackPoints;
            _itemsCollectionModels = new ItemsCollectionModels(updater.Entity.ItemsCollections);
            _stealthStateModel = new StealthStateModel(updater, _entity.StealthState);
            _workbenchSlotsModel = new WorkbenchSlotsModel(updater, updater.Entity.WorkbenchSlots, _businessMinimapModel);
            _slotWorkbenchesModel = new SlotWorkbenchesModel(updater, updater.Entity.SlotWorkbenchEntities, now, updateTimers);
            _workbenchSlotsComponent = updater.Entity.WorkbenchSlotsComponent;
            IBusinessDescription businessDescription = _entity.Context.References.Get<IBusinessDescription>("businesses")[0];
            _businessModel = new BusinessModel(updater, updater.Entity.Business, businessDescription);
            _inventories = new InventoriesModel(_entity.Id, updater, _entity.Inventories, logChannel, _businessModel.BusinessGradeChecker);
            _hungerField = new LimitedResourceField(updater, (LimitedResource)_entity.Hunger);
            _thirstField = new LimitedResourceField(updater, (LimitedResource)_entity.Thirst);
            _urineLevelField = new LimitedResourceField(updater, (LimitedResource)_entity.UrineLevel);
            _overdoseLevelField = new LimitedResourceField(updater, (LimitedResource)_entity.OverdoseLevel);
            Framework.Legacy.Core.Collection.IReadOnlyCollection<IRentalPlanDescription> rentalPlans = _entity.Context.References.Get<IRentalPlanDescription>("rental_plans");
            IRentedStoragesSettingsDescription rentedStoragesSettings = _entity.Context.References.Get<IRentedStoragesSettingsDescription>("rented_storages_settings")["0"];
            _storage = new StorageModel(
                updater,
                rentalPlans,
                updater.Entity.RentedStorages,
                _inventories,
                now,
                updater.Entity.Longs,
                updateTimers,
                rentedStoragesSettings);
            _dirtyLevelField = new LimitedResourceField(updater, (LimitedResource)_entity.DirtyLevel);
            _resourceModel = new ResourceFieldsModel(updater, _entity.Resources);
            _isQuickRatingQuestActiveField = new BoolField(updater, updater.Entity.IsQuickRatingQuestActive);
            Framework.Legacy.Core.Collection.IReadOnlyCollection<IAutopassLocationDescription> autopassLocations = _entity.Context.References.Get<IAutopassLocationDescription>("autopass_locations");
            _squadLocations = new SquadLocationsModel(updater, _businessMinimapModel, _businessModel, autopassLocations);
            _craftRecipes = new CraftRecipesModel(updater.Entity.CraftRecipeBook, _businessModel, _entity.Context.References);
            _afkModel = new AfkModel(updater, updater.Entity.AfkTs);
            _bikeSkins = new BikeSkinsModel(
                _entity.UnlockedSkins["bike"],
                _entity.Context.References.Get<ISkinGroupDescription>("skins")["bike"]);
            _skinsModel = new SkinsModel(
                updater,
                _entity.UnlockedSkins,
                _entity.Skins,
                _entity.Context.References.Get<ISkinGroupDescription>("skins"));
            IBikesSettingsDescription bikesSettings = _entity.Context.References.Get<IBikesSettingsDescription>("bikes_settings")[0];
            _bikeBusinessMinimapModel = new BikeBusinessMinimapModel(_businessModel, _businessMinimapModel, bikesSettings.BusinessGradeLock);
            _chatMode = new BoolField(updater, _entity.ChatMode);
            _isApartmentLiked = new BoolField(updater, _entity.IsApartmentLiked);
            _isApartmentLooted = new BoolField(updater, _entity.IsApartmentLooted);
            _rentingOutBusiness = new RentingOutBusinessModel(_businessMinimapModel, _businessModel, rentedStoragesSettings);
            _lootedFurniture = new ExpiringResourceField(updater, _entity.Resources.Get<ExpiringResource>("loot_furniture"));
            _useFurnitureEntityIndexField = new IntField(updater, _entity.UseFurnitureEntityIndex);
            _delayedLeaveTs = new LongField(updater, _entity.DelayedLeaveModel);
            _deathModel = new DeathModel(_entity.DeathReason, _entity.KillerName);
            _furnitureCollection = new FurnitureCollectionModel(
                _entity.BattleFurniture,
                _entity.Context.References.Get<IFurnitureDescription>("furniture"));
            _invisibleBlockTsField = new GenericField<IHidingZoneInfo, long>(
                updater,
                handler => _entity.HidingZoneInfo.BlockOverTsChanged += handler,
                handler => _entity.HidingZoneInfo.BlockOverTsChanged -= handler,
                () => _entity.HidingZoneInfo.BlockOverTs);
            _invisibleModel = new InvisibleModel();
            IPvpSettingsDescription pvpSettings = _entity.Context.References.Get<IPvpSettingsDescription>("pvp_settings")[0];
            _pvpMinimapBusinessModel = new PvpMinimapBusinessModel(_businessMinimapModel, _businessModel, pvpSettings.RequiredBusinessGrade);
            AddListeners();
        }

        // PORTED_RVA: 0x8a45bb8
        public void Predicted(long ts)
        {
            _playerUpdater.Prediction(ts);
        }

        // PORTED_RVA: 0x8a45c10
        public bool TryGetSlotWithGatheringTool(string resourceGroup, int requiredTier, out IInventoryModel inventory, out ISlotModel slotModel)
        {
            IInventoryModel equipInventory = _inventories.GetInventory("equip");
            ISlotModel slot = equipInventory.GetSlot("hands");
            if (CheckSlotForGatheringTool(slot, resourceGroup, requiredTier))
            {
                inventory = equipInventory;
                slotModel = slot;
                return true;
            }

            slot = equipInventory.GetSlot("quick");
            if (CheckSlotForGatheringTool(slot, resourceGroup, requiredTier))
            {
                inventory = equipInventory;
                slotModel = slot;
                return true;
            }

            slot = equipInventory.GetSlot("quick_2");
            if (CheckSlotForGatheringTool(slot, resourceGroup, requiredTier))
            {
                inventory = equipInventory;
                slotModel = slot;
                return true;
            }

            IInventoryModel backpackInventory = _inventories.GetInventory("backpack");
            ISlotModel backpackSlot = backpackInventory.Slots.FirstOrDefault(s => CheckSlotForGatheringTool(s, resourceGroup, requiredTier));
            if (backpackSlot != null)
            {
                inventory = backpackInventory;
                slotModel = backpackSlot;
                return true;
            }

            inventory = null;
            slotModel = null;
            return false;
        }

        // PORTED_RVA: 0x8a460ec
        private bool CheckSlotForGatheringTool(ISlotModel slot, string resourceGroup, int requiredTier)
        {
            if (slot.IsEmpty())
            {
                return false;
            }

            IGatheringToolDescription gatheringTool = slot.ItemDescription.GatheringTool;
            if (gatheringTool != null && gatheringTool.Tier >= requiredTier && gatheringTool.ResourceGroup == resourceGroup)
            {
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x679b024
        public T TypedHealthModel<T>() where T : IHealthModel
        {
            return (T)_healthModel;
        }

        // PORTED_RVA: 0x8a44f20
        private void AddListeners()
        {
            _inventories.Init();
            _slots.AddListener();
            _selectedSpellField.AddListener();
            _maxHealth.AddListener();
            _maxHealthRadiationModifier.AddListener();
            _healthModel.AddListeners();
            _appearanceModel.AddListener();
            _selectedSkinsModel.AddListener();
            _inputIndex.AddListener();
            _radArmor.AddListener();
            _armor.AddListener();
            _weaponBreakTime.AddListener();
            _toolBreakTime.AddListener();
            _speedIncreaseModifierField.AddListener();
            _speedDecreaseModifierField.AddListener();
            _gatheredItems.AddListener();
            _lostItems.AddListener();
            _inboxVersion.AddListener();
            _radiationBackgroundLevel.AddListener();
            _itemsCollectionModels.AddListeners();
            _buffsModel.AddListener();
            _stealthStateModel.AddListeners();
            _slotWorkbenchesModel.AddListener();
            _businessModel.AddListener();
            _hungerField.AddListener();
            _thirstField.AddListener();
            _urineLevelField.AddListener();
            _overdoseLevelField.AddListener();
            _storage.AddListeners();
            _dirtyLevelField.AddListener();
            _resourceModel.AddListener();
            _isQuickRatingQuestActiveField.AddListener();
            _squadLocations.AddListeners();
            _craftRecipes.AddListeners();
            _afkModel.AddListener();
            _bikeSkins.AddListeners();
            _skinsModel.AddListeners();
            _bikeBusinessMinimapModel.AddListener();
            _chatMode.AddListener();
            _isApartmentLiked.AddListener();
            _isApartmentLooted.AddListener();
            _rentingOutBusiness.AddListeners();
            _lootedFurniture.AddListener();
            _useFurnitureEntityIndexField.AddListener();
            _delayedLeaveTs.AddListener();
            _furnitureCollection.AddListeners();
            _invisibleBlockTsField.AddListener();
            _pvpMinimapBusinessModel.AddListeners();
        }

        // PORTED_RVA: 0x8a47628
        private void RemoveListeners()
        {
            _inputIndex.RemoveListener();
            _radArmor.RemoveListener();
            _armor.RemoveListener();
            _weaponBreakTime.RemoveListener();
            _toolBreakTime.RemoveListener();
            _speedIncreaseModifierField.RemoveListener();
            _speedDecreaseModifierField.RemoveListener();
            _gatheredItems.RemoveListener();
            _lostItems.RemoveListener();
            _inboxVersion.RemoveListener();
            _radiationBackgroundLevel.RemoveListener();
            _itemsCollectionModels.RemoveListeners();
            _buffsModel.RemoveListener();
            _storage.RemoveListeners();
            _slotWorkbenchesModel.RemoveListener();
            _businessModel.RemoveListener();
            _slots.RemoveListener();
            _selectedSpellField.RemoveListener();
            _maxHealth.RemoveListener();
            _maxHealthRadiationModifier.RemoveListener();
            _healthModel.RemoveListeners();
            _appearanceModel.RemoveListener();
            _selectedSkinsModel.RemoveListener();
            _stealthStateModel.RemoveListeners();
            _hungerField.RemoveListener();
            _thirstField.RemoveListener();
            _urineLevelField.RemoveListener();
            _overdoseLevelField.RemoveListener();
            _dirtyLevelField.RemoveListener();
            _resourceModel.RemoveListener();
            _isQuickRatingQuestActiveField.RemoveListener();
            _squadLocations.RemoveListeners();
            _craftRecipes.RemoveListeners();
            _afkModel.RemoveListener();
            _bikeSkins.RemoveListeners();
            _skinsModel.RemoveListeners();
            _bikeBusinessMinimapModel.RemoveListener();
            _chatMode.RemoveListener();
            _isApartmentLiked.RemoveListener();
            _isApartmentLooted.RemoveListener();
            _rentingOutBusiness.RemoveListeners();
            _lootedFurniture.RemoveListener();
            _useFurnitureEntityIndexField.RemoveListener();
            _delayedLeaveTs.RemoveListener();
            _furnitureCollection.RemoveListeners();
            _invisibleBlockTsField.RemoveListener();
            _pvpMinimapBusinessModel.RemoveListeners();
        }

        // PORTED_RVA: 0x8a485f8
        public void Dispose()
        {
            RemoveListeners();
            _inventories.Dispose();
            _stunModel.Dispose();
            _timeEffectsModel.Dispose();
            _navModel.Dispose();
            _moveModel.Dispose();
            _infoAgentsComponent.Dispose();
            _workbenchSlotsModel.Dispose();
        }
    }
}
