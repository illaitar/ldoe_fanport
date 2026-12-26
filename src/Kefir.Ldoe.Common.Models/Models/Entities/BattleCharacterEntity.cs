// PORTED_CLASS: Models.Entities.BattleCharacterEntity
using System.Collections.Generic;
using System.Linq;
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Ecs.Resource;
using Framework.Legacy.Ecs.Strategy;
using Framework.Legacy.Ecs.String;
using Framework.Legacy.Resource.Limited;
using Framework.Legacy.Resource.Static;
using Models.Collection;
using Models.HealCounter;
using Models.Model.ActiveBuffs;
using Models.Model.AfkSettings;
using Models.Model.AfkTs;
using Models.Model.Appearance;
using Models.Model.AppearanceDescription;
using Models.Model.BattleBike;
using Models.Model.BattleInputContainer;
using Models.Model.BattleQuickRating;
using Models.Model.BoolModel;
using Models.Model.Business;
using Models.Model.Byte;
using Models.Model.CharacterDescription;
using Models.Model.ClanRank;
using Models.Model.Contracts.Contract;
using Models.Model.Contracts.Contracts;
using Models.Model.CraftRecipeBook;
using Models.Model.CraftRecipesPoolsGroup;
using Models.Model.DeathReason;
using Models.Model.DelayedLeaveModel;
using Models.Model.DescribedLong;
using Models.Model.DirtyLevel;
using Models.Model.DoubleResource;
using Models.Model.Furniture;
using Models.Model.FurnitureDescription;
using Models.Model.HealthHistory;
using Models.Model.HidingZoneInfo;
using Models.Model.InboxMigration;
using Models.Model.Int;
using Models.Model.Inventories;
using Models.Model.Inventory;
using Models.Model.InventoryInfoAgents;
using Models.Model.InventoryItem;
using Models.Model.InventoryItemsModel;
using Models.Model.ItemsCollection;
using Models.Model.LocationTriggers;
using Models.Model.Long;
using Models.Model.MapPoint;
using Models.Model.QuickRatingDescription;
using Models.Model.QuickRatingQuest;
using Models.Model.RentedStorage;
using Models.Model.SelectedBattleAgent;
using Models.Model.SelectedBuilderAgent;
using Models.Model.SelectedEntitiesAgent;
using Models.Model.SelectedGroups;
using Models.Model.SelectedRegularGridAgent;
using Models.Model.SelectedSkin;
using Models.Model.SelectedSpellCastController;
using Models.Model.Short;
using Models.Model.SkinGroup;
using Models.Model.SlotWorkbench;
using Models.Model.SlotWorkbenchEntities;
using Models.Model.SlotWorkbenchesLimits;
using Models.Model.Spell;
using Models.Model.SpellFilter;
using Models.Model.SpellInput;
using Models.Model.Spells;
using Models.Model.SpellSlot;
using Models.Model.SpellTarget;
using Models.Model.SpellTargetsSettingsDescription;
using Models.Model.StallSkins;
using Models.Model.State;
using Models.Model.Stats;
using Models.Model.StealthInput;
using Models.Model.StealthState;
using Models.Model.StringSetModel;
using Models.Model.TargetInput;
using Models.Model.TimeEffects;
using Models.Model.TimeEffectsCommands;
using Models.Model.Transform;
using Models.Model.UnlockedSkins;
using Models.Model.Vector2Model;
using Models.Model.WorkbenchSlot;
using Models.NavigationGrid.NavGridRaycaster;

namespace Models.Entities
{
    public class BattleCharacterEntity : Entity<BattleCharacterEntityDescription>, IBattleCharacterEntity, IEntity, IDescribedModel<IEntityDescription>, IModel, IProperty, IIdentified, IDescribed<IEntityDescription>
    {
        private readonly IBoolModel IsSync;
        private readonly IVector2Model Velocity;
        private readonly IBoolModel StopFlag;
        private readonly IBattleInputContainer BattleInputContainer;
        private readonly IBoolModel MovementInputInProcess;
        private readonly ITargetInput TargetInput;
        private readonly ISpellInput SpellInput;
        private readonly IStealthInput StealthInput;
        private readonly ISelectedEntitiesAgent EntitiesAgent;
        private readonly ISelectedRegularGridAgent RegularGridAgent;
        private readonly ISelectedBuilderAgent BuilderAgent;
        private readonly IStats Stats;
        private readonly IBoolModel DeathMark;
        private readonly ILong MaxHealthModifier;
        private readonly IByte MaxHealthRegenerationBlock;
        private readonly ISpellFilters SpellFilters;
        private readonly IModels<IState> States;
        private readonly IInt TimeEffectsRadiationBackgroundLevel;
        private readonly IInt ItemsRadiation;
        private readonly IInt Radiation;
        private readonly ITimeEffectsCommands TimeEffectsCommands;
        private readonly ISelectedModel<IMapPointDescription> PreviousMapPoint;
        private readonly IString PartyId;
        private readonly ISelectedGroups Groups;
        private readonly IByte BuilderBlock;
        private readonly IByte UseItemsBlock;
        private readonly IByte MoveItemsBlock;
        private readonly IByte UnsetItemsBlock;
        private readonly IByte ItemsCollectionBlock;
        private readonly IByte StealthInputBlock;
        private readonly IActiveBuffs Buffs;
        private readonly IShort ExtraWood;
        private readonly IShort ExtraIron;
        private readonly IShort HungerModifier;
        private readonly IShort ThirstModifier;
        private readonly IShort MedkitModifier;
        private readonly IShort FoodHealModifier;
        private readonly IDirtyLevelComponent DirtyLevelComponent;
        private readonly IInboxMigration BattleInboxMigration;
        private readonly ICraftRecipesPoolsGroup CraftRecipePools;
        private readonly IBoolModel IsReturnedFromBuilderShop;
        private readonly IBoolModel IsReturnedFromMetro;
        private readonly IBoolModel IsReturnedFromApartment;
        private readonly IHealCounter HealCounter;
        private readonly IQuickRatingQuest QuickRatingQuest;
        private readonly ILong SilverHelpTs;
        private readonly ILong PreviousHomeTs;
        private readonly IInt CharacterKillSilver;
        private readonly IStallSkins StallSkins;
        private readonly IBattleBike BattleBike;
        private readonly IFurniture Furniture;
        private readonly IModels<IUnlockedSkins> RoomSkins;
        private readonly IInt PvpRewardsLinePoints;
        private readonly LocationTriggersModel LocationTriggers;
        private readonly RaycasterModel Raycaster;
        private readonly IInt EquipRefillCounter;

        // PORTED_RVA: 0x8c1c94c
        public Int ClanTournamentScore { get; }

        // PORTED_RVA: 0x8c1c954
        public ILong LastChatTs { get; }

        // PORTED_RVA: 0x8c1c95c
        public ISelectedModel<ICharacterDescription> Character { get; }

        // PORTED_RVA: 0x8c1c964
        public ITransformModel Transform { get; }

        // PORTED_RVA: 0x8c1c96c
        public IInt NavCell { get; }

        // PORTED_RVA: 0x8c1c974
        public IByte NavNode { get; }

        // PORTED_RVA: 0x8c1c97c
        public ILong InputIndex { get; }

        // PORTED_RVA: 0x8c1c984
        public ISelectedBattleAgent BattleAgent { get; }

        // PORTED_RVA: 0x8c1c98c
        public IResource Health { get; }

        // PORTED_RVA: 0x8c1c994
        public ILong Armor { get; }

        // PORTED_RVA: 0x8c1c99c
        public ILong RadArmor { get; }

        // PORTED_RVA: 0x8c1c9a4
        public IDoubleResource SpeedIncModifier { get; }

        // PORTED_RVA: 0x8c1c9ac
        public IDoubleResource SpeedDecModifier { get; }

        // PORTED_RVA: 0x8c1c9b4
        public IHealthHistory HealthHistory { get; }

        // PORTED_RVA: 0x8c1c9bc
        public IDeathReason DeathReason { get; }

        // PORTED_RVA: 0x8c1c9c4
        public IString KillerName { get; }

        // PORTED_RVA: 0x8c1c9cc
        public ILong MaxHealth { get; }

        // PORTED_RVA: 0x8c1c9d4
        public ILong MaxHealthRadiationModifier { get; }

        // PORTED_RVA: 0x8c1c9dc
        public ISelectedSpell SelectedSpell { get; }

        // PORTED_RVA: 0x8c1c9e4
        public ISpellTarget SpellTarget { get; }

        // PORTED_RVA: 0x8c1c9ec
        public ISpells Spells { get; }

        // PORTED_RVA: 0x8c1c9f4
        public ISelectedSpellCastController SpellCastController { get; }

        // PORTED_RVA: 0x8c1c9fc
        public IModels<ISpellSlot> SpellSlots { get; }

        // PORTED_RVA: 0x8c1ca04
        public ILong Bubble { get; }

        // PORTED_RVA: 0x8c1ca0c
        public IByte Stunned { get; }

        // PORTED_RVA: 0x8c1ca14
        public IByte StunImmune { get; }

        // PORTED_RVA: 0x8c1ca1c
        public IResource Hunger { get; }

        // PORTED_RVA: 0x8c1ca24
        public IResource Thirst { get; }

        // PORTED_RVA: 0x8c1ca2c
        public IResource UrineLevel { get; }

        // PORTED_RVA: 0x8c1ca34
        public IResource OverdoseLevel { get; }

        // PORTED_RVA: 0x8c1ca3c
        public IResource DirtyLevel { get; }

        // PORTED_RVA: 0x8c1ca44
        public IInt RadiationBackgroundLevel { get; }

        // PORTED_RVA: 0x8c1ca4c
        public IInventories Inventories { get; }

        // PORTED_RVA: 0x8c1ca54
        public IInventoryInfoAgents InventoryInfoAgents { get; }

        // PORTED_RVA: 0x8c1ca5c
        public IInventoryItemsModel GatheredItems { get; }

        // PORTED_RVA: 0x8c1ca64
        public IInventoryItemsModel LostItems { get; }

        // PORTED_RVA: 0x8c1ca6c
        public ILong WeaponBrokeTs { get; }

        // PORTED_RVA: 0x8c1ca74
        public ILong ToolBrokeTs { get; }

        // PORTED_RVA: 0x8c1ca7c
        public ITimeEffects TimeEffects { get; }

        // PORTED_RVA: 0x8c1ca84
        public ISelectedModel<IClanRankDescription> ClanRank { get; }

        // PORTED_RVA: 0x8c1ca8c
        public ILong InboxVersion { get; }

        // PORTED_RVA: 0x8c1ca94
        public IModels<IResource> Resources { get; }

        // PORTED_RVA: 0x8c1ca9c
        public ILong CumulativePackPoints { get; }

        // PORTED_RVA: 0x8c1caa4
        public IModels<IDescribedLong> Longs { get; }

        // PORTED_RVA: 0x8c1caac
        public IItemsCollections ItemsCollections { get; }

        // PORTED_RVA: 0x8c1cab4
        public IAppearance Appearance { get; }

        // PORTED_RVA: 0x8c1cabc
        public IModels<ISelectedSkin> Skins { get; }

        // PORTED_RVA: 0x8c1cac4
        public IModels<IUnlockedSkins> UnlockedSkins { get; }

        // PORTED_RVA: 0x8c1cacc
        public IStealthState StealthState { get; }

        // PORTED_RVA: 0x8c1cad4
        public IWorkbenchSlots WorkbenchSlots { get; }

        // PORTED_RVA: 0x8c1cadc
        public ILong SlotWorkbenchEntitiesIndex { get; }

        // PORTED_RVA: 0x8c1cae4
        public ISlotWorkbenchEntities SlotWorkbenchEntities { get; }

        // PORTED_RVA: 0x8c1caec
        public ISlotWorkbenchesLimits SlotWorkbenchesLimits { get; }

        // PORTED_RVA: 0x8c1caf4
        public IWorkbenchSlotsComponent WorkbenchSlotsComponent { get; }

        // PORTED_RVA: 0x8c1cafc
        public IContracts Contracts { get; }

        // PORTED_RVA: 0x8c1cb04
        public ICraftRecipeBook CraftRecipeBook { get; }

        // PORTED_RVA: 0x8c1cb0c
        public IModels<IRentedStorage> RentedStorages { get; }

        // PORTED_RVA: 0x8c1cb14
        public IBoolModel IsMetro { get; }

        // PORTED_RVA: 0x8c1cb1c
        public IStringSetModel ViewedStalls { get; }

        // PORTED_RVA: 0x8c1cb24
        public IStringSetModel LikedStalls { get; }

        // PORTED_RVA: 0x8c1cb2c
        public IBattleQuickRating BattleQuickRating { get; }

        // PORTED_RVA: 0x8c1cb34
        public IBoolModel IsQuickRatingQuestActive { get; }

        // PORTED_RVA: 0x8c1cb3c
        public IBusiness Business { get; }

        // PORTED_RVA: 0x8c1cb44
        public IAfkTs AfkTs { get; }

        // PORTED_RVA: 0x8c1cb4c
        public IEnumerable<IInventory> ClientOtherReplicationInventories
        {
            get => Description.ClientOtherInventoriesReplication.Select(inventoryId => Inventories[inventoryId]);
        }

        // PORTED_RVA: 0x8c1cbf4
        public IBoolModel ChatMode { get; }

        // PORTED_RVA: 0x8c1cbfc
        public IBoolModel IsApartmentOwner { get; }

        // PORTED_RVA: 0x8c1cc04
        public IFurniture BattleFurniture { get; }

        // PORTED_RVA: 0x8c1cc0c
        public IBoolModel IsApartmentLiked { get; }

        // PORTED_RVA: 0x8c1cc14
        public IBoolModel IsApartmentLooted { get; }

        // PORTED_RVA: 0x8c1cc1c
        public IInt UseFurnitureEntityIndex { get; }

        // PORTED_RVA: 0x8c1cc24
        public IHidingZoneInfo HidingZoneInfo { get; }

        // PORTED_RVA: 0x8c1cc2c
        public IDelayedLeaveModel DelayedLeaveModel { get; }

        // PORTED_RVA: 0x8c167f8
        public BattleCharacterEntity(string id, BattleCharacterEntityDescription description, IEntityContext context)
            : base(id, description, context)
        {
            var references = context.References;
            var allKeysStrategy = new AllKeysStrategy();

            var characters = references.Get<ICharacterDescription>("characters");
            var resources = references.Get<IResourceDescription>("resources");
            var doubleResources = references.Get<IDoubleResourceDescription>("double_resources");
            var spellTargetsSettings = references.Get<ISpellTargetsSettingsDescription>("spell_targets_settings");
            var inventories = references.Get<IInventoryDescription>("inventories");
            var mapPoints = references.Get<IMapPointDescription>("map_points");
            var strings = references.Get<IStringDescription>("strings");
            var clanRanks = references.Get<IClanRankDescription>("clan_ranks");
            var workbenchSlots = references.Get<IWorkbenchSlotDescription>("workbench_slots");
            var slotWorkbenches = references.Get<ISlotWorkbenchDescription>("slot_workbenches");
            var entities = references.Get<IEntityDescription>("entities");
            var inventoryItems = references.Get<IInventoryItemDescription>("inventory_items");
            var spellSlots = references.Get<ISpellSlotDescription>("spell_slots");
            var states = references.Get<IStateDescription>("states");
            var longs = references.Get<ILongDescription>("longs");
            var selfItemsCollections = references.Get<IItemsCollectionDescription>("self_items_collections");
            var appearanceDescriptions = references.Get<IAppearanceDescription>("appearance");
            var skins = references.Get<ISkinGroupDescription>("skins");
            var craftRecipeBooks = references.Get<ICraftRecipeBookDescription>("craft_recipe_book");
            var craftRecipesPoolsGroups = references.Get<ICraftRecipesPoolsGroupDescription>("craft_recipes_pools_groups");
            var rentedStorages = references.Get<IRentedStorageDescription>("rented_storages");
            var quickRatings = references.Get<IQuickRatingDescription>("quick_ratings");
            var afkSettings = references.Get<IAfkSettingsDescription>("afk_settings");
            var contracts = references.Get<IContractDescription>("contracts");
            var businesses = references.Get<IBusinessDescription>("businesses");
            var roomSkins = references.Get<ISkinGroupDescription>("room_skins");
            var killerStrings = references.Get<IStringDescription>("strings");
            var furniture = references.Get<IFurnitureDescription>("furniture");

            var healthDescription = resources.Get<IStaticResourceDescription>("health");
            var hungerDescription = resources.Get<ILimitedResourceDescription>("hunger");
            var thirstDescription = resources.Get<ILimitedResourceDescription>("thirst");
            var urineLevelDescription = resources.Get<ILimitedResourceDescription>("urine_level");
            var overdoseLevelDescription = resources.Get<ILimitedResourceDescription>("overdose_level");
            var dirtyLevelDescription = resources.Get<ILimitedResourceDescription>("dirty_level");
            var speedModifierDescription = doubleResources["speed_modifier"];
            var spellTargetsSettingDescription = spellTargetsSettings["default"];
            var partyIdDescription = strings["party_id"];
            var appearanceDescription = appearanceDescriptions["0"];
            var craftRecipeBookDescription = craftRecipeBooks["0"];
            var quickRatingDescription = quickRatings["0"];
            var craftRecipesPoolsGroupDescription = craftRecipesPoolsGroups["0"];
            var afkSettingsDescription = afkSettings["0"];
            var businessDescription = businesses["0"];
            var tagNameDescription = killerStrings["tag_name"];

            IsSync = AddProperty(new BoolModel("is_sync", this));
            LastChatTs = AddProperty(new Long("last_chat_ts", this));
            Character = AddProperty(new SelectedModel<ICharacterDescription>("d", this, characters));
            Transform = AddProperty(new TransformModel("t", this));
            NavCell = AddProperty(new Int("nav_cell", this));
            NavNode = AddProperty(new Byte("nav_node", this));
            Velocity = AddProperty(new Vector2Model("v", this));
            StopFlag = AddProperty(new BoolModel("s", this));
            InputIndex = AddProperty(new Long("ii", this));
            BattleInputContainer = AddProperty(new BattleInputContainer("battle_input_container", this));
            MovementInputInProcess = AddProperty(new BoolModel("movement_input_in_process", this));
            TargetInput = AddProperty(new TargetInput("target_input", this));
            SpellInput = AddProperty(new SpellInput("spell_input", this));
            StealthInput = AddProperty(new StealthInput("stealth_input", this));
            EntitiesAgent = AddProperty(new SelectedEntitiesAgent("entities_agent", this));
            RegularGridAgent = AddProperty(new SelectedRegularGridAgent("regular_grid_agent", this));
            BattleAgent = AddProperty(new SelectedBattleAgent("battle_agent", this));
            BuilderAgent = AddProperty(new SelectedBuilderAgent("builder_agent", this));
            Health = AddProperty(new StaticResource("h", this, healthDescription));
            Armor = AddProperty(new Long("armor", this));
            RadArmor = AddProperty(new Long("rad_armor", this));
            Stats = AddProperty(new Stats("stats", this));
            SpeedIncModifier = AddProperty(new DoubleResource("speed_inc_modifier", this, speedModifierDescription));
            SpeedDecModifier = AddProperty(new DoubleResource("speed_dec_modifier", this, speedModifierDescription));
            HealthHistory = AddProperty(new HealthHistory("hh", this));
            DeathReason = AddProperty(new DeathReason("dr", this));
            DeathMark = AddProperty(new BoolModel("death_mark", this));
            KillerName = AddProperty(new Framework.Legacy.Ecs.String.String("killer_name", this, tagNameDescription));
            MaxHealth = AddProperty(new Long("max_health", this));
            MaxHealthRadiationModifier = AddProperty(new Long("max_health_radiation_modifier", this));
            MaxHealthModifier = AddProperty(new Long("max_health_modifier", this));
            MaxHealthRegenerationBlock = AddProperty(new Byte("max_health_regeneration_block", this));
            SelectedSpell = AddProperty(new SelectedSpell("sp", this));
            SpellTarget = AddProperty(new SpellTarget("st", this, spellTargetsSettingDescription));
            Spells = AddProperty(new Spells("spells", this));
            SpellCastController = AddProperty(new SelectedSpellCastController("spell_cast_controller", this));
            SpellSlots = AddProperty(new LazyModels<ISpellSlotDescription, ISpellSlot>("spell_slots", this, spellSlots, allKeysStrategy));
            SpellFilters = AddProperty(new SpellFilters("spell_filters", this));
            Bubble = AddProperty(new Long("bubble", this));
            States = AddProperty(new LazyModels<IStateDescription, IState>("sts", this, states, allKeysStrategy));
            Stunned = AddProperty(new Byte("stunned", this));
            StunImmune = AddProperty(new Byte("stun_immune", this));

            var dirtyLevel = new LimitedResource("dirty_level", this, dirtyLevelDescription);
            Hunger = AddProperty(new LimitedResource("hunger", this, hungerDescription));
            Thirst = AddProperty(new LimitedResource("thirst", this, thirstDescription));
            UrineLevel = AddProperty(new LimitedResource("urine_level", this, urineLevelDescription));
            OverdoseLevel = AddProperty(new LimitedResource("overdose_level", this, overdoseLevelDescription));
            DirtyLevel = AddProperty(dirtyLevel);

            RadiationBackgroundLevel = AddProperty(new Int("radiation_background_level", this));
            TimeEffectsRadiationBackgroundLevel = AddProperty(new Int("time_effects_radiation_background", this));
            ItemsRadiation = AddProperty(new Int("items_radiation", this));
            Radiation = AddProperty(new Int("radiation", this));

            var inventoriesStrategies = new Dictionary<string, IStrategy>
            {
                { "client_self", allKeysStrategy },
                { "client_other", new KeysStrategy(description.ClientOtherInventoriesReplication) }
            };
            var inventoriesStrategy = new DefinitionStrategy(new SimpleDictionaryCollection<IStrategy>(inventoriesStrategies));
            var inventoriesProxy = new ProxyCollection<IInventoryDescription>(inventories, new List<string>
            {
                "backpack",
                "equip",
                "garage_box_0",
                "rented_storage_0",
                "rented_storage_1",
                "bike"
            });
            Inventories = AddProperty(new Inventories("inventories", this, inventoriesProxy, inventoriesStrategy));
            InventoryInfoAgents = AddProperty(new InventoryInfoAgents("inventory_info_agents", this));
            GatheredItems = AddProperty(new InventoryItemsModel("gathered_items", this));
            LostItems = AddProperty(new InventoryItemsModel("lost_items", this));
            WeaponBrokeTs = AddProperty(new Long("wbt", this));
            ToolBrokeTs = AddProperty(new Long("tbt", this));
            TimeEffects = AddProperty(new TimeEffects("time_effects", this));
            TimeEffectsCommands = AddProperty(new TimeEffectsCommands("time_effects_commands", this));
            PreviousMapPoint = AddProperty(new SelectedModel<IMapPointDescription>("previous_map_point", this, mapPoints));
            PartyId = AddProperty(new Framework.Legacy.Ecs.String.String("party_id", this, partyIdDescription));
            ClanRank = AddProperty(new SelectedModel<IClanRankDescription>("clan_rank", this, clanRanks));
            Groups = AddProperty(new SelectedGroups("groups", this));
            BuilderBlock = AddProperty(new Byte("builder_block", this));
            UseItemsBlock = AddProperty(new Byte("use_items_block", this));
            MoveItemsBlock = AddProperty(new Byte("move_items_block", this));
            UnsetItemsBlock = AddProperty(new Byte("unset_items_block", this));
            ItemsCollectionBlock = AddProperty(new Byte("items_collection_block", this));
            StealthInputBlock = AddProperty(new Byte("stealth_input_block", this));
            InboxVersion = AddProperty(new Long("inbox_version", this));

            var resourcesProxy = new ProxyCollection<IResourceDescription>(resources, new List<string>
            {
                "sync_coins",
                "sync_coins_external_diff",
                "free_water",
                "free_food",
                "silver",
                "silver_external_diff",
                "gold",
                "gold_external_diff",
                "stall_likes_limit",
                "silver_fix",
                "inventory_transfer",
                "contracts_update",
                "loot_furniture",
                "platinum",
                "platinum_external_diff"
            });
            var resourcesStrategy = new KeysStrategy(new List<string>
            {
                "sync_coins",
                "free_water",
                "free_food",
                "silver",
                "gold",
                "stall_likes_limit",
                "inventory_transfer",
                "contracts_update",
                "loot_furniture"
            });
            Resources = AddProperty(new LazyModels<IResourceDescription, IResource>("resources", this, resourcesProxy, resourcesStrategy));
            CumulativePackPoints = AddProperty(new Long("cumulative_pack_points", this));
            Buffs = AddProperty(new ActiveBuffs("buffs", this));
            ExtraWood = AddProperty(new Short("extra_wood", this));
            ExtraIron = AddProperty(new Short("extra_iron", this));
            HungerModifier = AddProperty(new Short("hunger_modifier", this));
            ThirstModifier = AddProperty(new Short("thirst_modifier", this));
            MedkitModifier = AddProperty(new Short("medkit_modifier", this));
            FoodHealModifier = AddProperty(new Short("food_heal_modifier", this));
            Longs = AddProperty(new LazyModels<ILongDescription, IDescribedLong>("longs", this, longs, allKeysStrategy));
            ItemsCollections = AddProperty(new ItemsCollections("items_collections", this, selfItemsCollections, allKeysStrategy));
            Appearance = AddProperty(new Appearance("appearance", this, appearanceDescription));
            var skinsProxy = new ProxyCollection<ISkinGroupDescription>(skins, new List<string>
            {
                "backpack",
                "underwear"
            });
            Skins = AddProperty(new LazyModels<ISkinGroupDescription, ISelectedSkin>("skins", this, skinsProxy, allKeysStrategy));
            UnlockedSkins = AddProperty(new LazyModels<ISkinGroupDescription, IUnlockedSkins>("unlocked_skins", this, skins, allKeysStrategy));
            StealthState = AddProperty(new StealthState("stealth_state", this));
            DirtyLevelComponent = AddProperty(new DirtyLevelComponent("dirty_level_component", this, dirtyLevel, Character));
            Business = AddProperty(new Business("business", this, businessDescription));

            var slotWorkbenchDescription = entities["slot_workbench"];
            WorkbenchSlots = AddProperty(new WorkbenchSlots("workbench_slots", this, workbenchSlots, allKeysStrategy));
            SlotWorkbenchEntitiesIndex = AddProperty(new Long("slot_workbench_entities_index", this));
            SlotWorkbenchEntities = AddProperty(new SlotWorkbenchEntities("slot_workbench_entities", this, characters, slotWorkbenchDescription));
            SlotWorkbenchesLimits = AddProperty(new SlotWorkbenchesLimits("slot_workbenches_limits", this));
            WorkbenchSlotsComponent = AddProperty(new WorkbenchSlotsComponent("workbench_slots_component", this, WorkbenchSlots, SlotWorkbenchEntitiesIndex, SlotWorkbenchEntities, SlotWorkbenchesLimits, slotWorkbenchDescription, slotWorkbenches, Business));

            Contracts = AddProperty(new Contracts("contracts", this, contracts, allKeysStrategy));
            BattleInboxMigration = AddProperty(new InboxMigration("battle_inbox_migration", this, inventoryItems));
            CraftRecipeBook = AddProperty(new CraftRecipeBook("craft_recipe_book", this, craftRecipeBookDescription));
            CraftRecipePools = AddProperty(new CraftRecipesPoolsGroup("craft_recipe_pools", this, craftRecipesPoolsGroupDescription));
            RentedStorages = AddProperty(new LazyModels<IRentedStorageDescription, IRentedStorage>("rented_storages", this, rentedStorages, allKeysStrategy));
            IsMetro = AddProperty(new BoolModel("is_metro", this));
            IsReturnedFromMetro = AddProperty(new BoolModel("is_returned_from_metro", this));
            IsReturnedFromApartment = AddProperty(new BoolModel("is_returned_from_apartment", this));
            IsReturnedFromBuilderShop = AddProperty(new BoolModel("is_returned_from_builder_shop", this));
            ViewedStalls = AddProperty(new StringSetModel("viewed_stalls", this));
            LikedStalls = AddProperty(new StringSetModel("liked_stalls", this));
            HealCounter = AddProperty(new Models.HealCounter.HealCounter("heal_counter", this));
            BattleQuickRating = AddProperty(new BattleQuickRating("battle_qr", this));
            QuickRatingQuest = AddProperty(new QuickRatingQuest("qr_quest", this, quickRatingDescription));
            IsQuickRatingQuestActive = AddProperty(new BoolModel("is_qr_quest_active", this));
            SilverHelpTs = AddProperty(new Long("silver_help_ts", this));
            PreviousHomeTs = AddProperty(new Long("previous_home_ts", this));
            CharacterKillSilver = AddProperty(new Int("character_kill_silver", this));
            AfkTs = AddProperty(new AfkTs("afk_ts", this, afkSettingsDescription));
            StallSkins = AddProperty(new StallSkins("stall_skins", this));
            BattleBike = AddProperty(new BattleBike("battle_bike", this));
            ChatMode = AddProperty(new BoolModel("chat_mode", this));
            IsApartmentOwner = AddProperty(new BoolModel("is_apartment_owner", this));
            Furniture = AddProperty(new Furniture("furniture", this, furniture));
            BattleFurniture = AddProperty(new Furniture("battle_furniture", this, furniture));
            RoomSkins = AddProperty(new LazyModels<ISkinGroupDescription, IUnlockedSkins>("room_skins", this, roomSkins, allKeysStrategy));
            IsApartmentLiked = AddProperty(new BoolModel("is_apartment_liked", this));
            IsApartmentLooted = AddProperty(new BoolModel("is_apartment_looted", this));
            UseFurnitureEntityIndex = AddProperty(new Int("use_furniture_entity_index", this, -1));
            HidingZoneInfo = AddProperty(new HidingZoneInfo("hiding_zone_info", this));
            PvpRewardsLinePoints = AddProperty(new Int("pvp_rewards_line_points", this));
            DelayedLeaveModel = AddProperty(new DelayedLeaveModel("delayed_leave", this));
            LocationTriggers = AddProperty(new LocationTriggersModel("location_triggers", this));
            Raycaster = AddProperty(new RaycasterModel("navgrid_raycaster", this));
            EquipRefillCounter = AddProperty(new Int("equip_refill_counter", this));
            ClanTournamentScore = AddProperty(new Int("clan_tournament_score", this));
        }
    }
}
