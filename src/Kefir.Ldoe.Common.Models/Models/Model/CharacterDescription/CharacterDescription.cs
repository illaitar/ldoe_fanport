// PORTED_CLASS: Models.Model.CharacterDescription.CharacterDescription
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Resource;
using Framework.Legacy.Utility.Custom;
using Models.ArmorDamageReduction;
using Models.Maths;
using Models.Model.Byte;
using Models.Model.CharacterDescription.Metrics;
using Models.Model.CharacterObstacleDescription;
using Models.Model.Contracts.Contract;
using Models.Model.DamageModifier;
using Models.Model.DeathrattleEffect;
using Models.Model.DeathReason;
using Models.Model.DirtyLevel;
using Models.Model.DoubleResource;
using Models.Model.DurabilityLossDescription;
using Models.Model.EntityFilter;
using Models.Model.FurnitureDescription;
using Models.Model.GatheringResource;
using Models.Model.Inventory;
using Models.Model.InventoryItemBuilder;
using Models.Model.ItemDropDescription;
using Models.Model.ItemsCollection;
using Models.Model.Long;
using Models.Model.NaturalNeedDescription;
using Models.Model.QuickTournament;
using Models.Model.RadiationBackground;
using Models.Model.Spell;
using Models.Model.SpellSelector;
using Models.Model.Stats;
using Models.Model.StealthState;
using Models.Model.TimeEffect;
using Models.Model.Vector2Model;
using Models.Model.WorkbenchDescription;

namespace Models.Model.CharacterDescription
{
    public class CharacterDescription : Identified, ICharacterDescription, IIdentified
    {
        private readonly int CoopScore;
        private readonly IEntityDescription _entity;
        private readonly float _speed;
        private readonly float _minSpeed;
        private readonly int _health;
        private readonly int _minMaxHealth;
        private readonly int _armor;
        private readonly bool _isPlayer;
        private readonly IRadiationBackgroundDescription _radiationBackground;
        private readonly ICharacterObstacleDescription _obstacle;
        private readonly bool _obstacleRemoveOnDeath;
        private readonly string _behaviorTree;
        private readonly ISpellSelectorDescription _spellSelector;
        private readonly float _aggroDistance;
        private readonly float _spawnDistance;
        private readonly float _followDistance;
        private readonly bool _isAggro;
        private readonly long _aggroSearchCooldown;
        private readonly float _aggroRadius;
        private readonly IEntityFilterDescription _aggroFilter;
        private readonly int _firstAggroStartPoints;
        private readonly long _pathfindingSmoothCooldown;
        private readonly long _pathfindingRepathCooldown;
        private readonly float _patrolSpeedModifier;
        private readonly float _patrolMinDistance;
        private readonly float _patrolMaxDistance;
        private readonly float _directedPatrolAngle;
        private readonly long _patrolAwaitMinTime;
        private readonly long _patrolAwaitMaxTime;
        private readonly bool _removeOnDeath;
        private readonly bool _stopOnDeath;
        private readonly bool _lootOnDeath;
        private readonly string _lootCharacter;
        private readonly string _lootInventory;
        private readonly bool _dropLoot;
        private readonly Framework.Legacy.Core.Collection.IReadOnlyCollection<IInventoryDescription> _fromInventories;
        private readonly Framework.Legacy.Core.Collection.IReadOnlyCollection<IInventoryItemBuilder> _lootItems;
        private readonly ICollection<string> _spells;
        private readonly long _lifetimeLimit;
        private readonly long _emptyLifetimeLimit;
        private readonly bool _bindByDamage;
        private readonly long _bindTime;
        private readonly IDurabilityLossDescription _attackDurabilityLoss;
        private readonly IDurabilityLossDescription _defenseDurabilityLoss;
        private readonly Framework.Legacy.Core.Collection.IReadOnlyCollection<ITimeEffectDescription> _timeEffects;
        private readonly Framework.Legacy.Core.Collection.IReadOnlyCollection<IDeathrattleEffectDescription> _deathrattleEffects;
        private readonly bool _isDestroyOnDrop;
        private readonly float _destroyOnDropProbability;
        private readonly IItemDropDescription _itemDrop;
        private readonly bool _canBeStunned;
        private readonly float _shareAggroRadius;
        private readonly Framework.Legacy.Core.Collection.IReadOnlyCollection<IEntityDescription> _shareAggroEntities;
        private readonly IDamageModifierDescription _damageModifier;
        private readonly bool _hasEffects;
        private readonly IItemsCollectionDescription _itemsCollectionDescription;
        private readonly Framework.Legacy.Core.Collection.IReadOnlyCollection<IInventoryDescription> _infoInventories;
        private readonly IGatheringResourceDescription _gatheringResource;
        private readonly Vector2D _boundingBoxSize;
        private readonly bool _hasInventories;
        private readonly Framework.Legacy.Core.Collection.IReadOnlyCollection<INaturalNeedDescription> _naturalNeeds;
        private readonly bool _isCollectingPoints;
        private readonly long _points;
        private readonly bool _isLootPartyBonusAvailable;
        private readonly int _battleEmptinessPoints;
        private readonly bool _stealthCrits;
        private readonly long StealthCritsDuration;
        private readonly bool HandsDamageTypeImmune;
        private readonly ICollection<IEntity> _killerEntities = new HashSet<IEntity>();
        private readonly ICollection<IEntity> _awardEntities = new HashSet<IEntity>();
        private readonly bool _usePvpBonusRewardAmountModifier;
        private readonly ICharacterDescriptionMetrics _metrics;
        private readonly bool HasHealth;
        private readonly long SmoothStartTs;
        private readonly long SmoothStartStep;
        private readonly string EquipInventory;
        private readonly float AggroDirtyRadius;
        private readonly float AggroStealthAngle;
        private readonly int QuickTournamentPoints;
        private readonly float QuickTournamentPointsEliteModifier;
        private readonly IContractDescription ContractOnDeath;
        private readonly IFurnitureDescription FurnitureReward;
        private readonly long SpellAffectHidingBlockDuration;
        private readonly bool FilterHiddenTargetsInSearch;
        private readonly CharacterDirectionalDamageBlockerDescription DirectionalDamageBlockerDescription;
        private readonly Framework.Legacy.Core.Collection.IReadOnlyCollection<CharacterLocationTriggersDescription> LocationTriggers;
        private readonly long DisableObstaclesDelay;
        private readonly IDeathReasonDescription DeathReason;
        private readonly bool ArmorDamageReduction;
        private readonly IArmorDamageReduction DefaultArmorDamageReduction;
        private readonly IArmorDamageReduction PvpArmorDamageReduction;
        private readonly bool _hasOwner;
        private readonly IDirtyLevelSettingsDescription DirtyLevelSettings;
        private readonly bool NeedSendKillAnalytics;
        private readonly int SilverReward;
        private readonly IResourceDescription SilverResource;
        private readonly bool HasHealthHistory;
        private readonly List<IEntity> _playersGroupBuffer = new List<IEntity>(2);

        // PORTED_RVA: 0x8be40b8
        public int Health => _health;

        // PORTED_RVA: 0x8be40c0
        public int MinMaxHealth => _minMaxHealth;

        // PORTED_RVA: 0x8be4564
        public int Armor => _armor;

        // PORTED_RVA: 0x8be456c
        public IRadiationBackgroundDescription RadiationBackground => _radiationBackground;

        // PORTED_RVA: 0x8be4574
        public float Speed => _speed;

        // PORTED_RVA: 0x8be457c
        public float StealthSpeedModifier { get; }

        // PORTED_RVA: 0x8be4908
        public bool IsPlayer => _isPlayer;

        // PORTED_RVA: 0x8be4910
        public IQuickTournamentDescription QuickTournament { get; }

        // PORTED_RVA: 0x8be4918
        public long SpellCastStartHidingBlockDuration { get; }

        // PORTED_RVA: 0x8be4920
        public long LockTime { get; }

        // PORTED_RVA: 0x8be4928
        public bool IsLockedForTime => LockTime > 0L;

        // PORTED_RVA: 0x8be4938
        public IGatheringResourceDescription GatheringResource => _gatheringResource;

        // PORTED_RVA: 0x8be4940
        public Vector2D BoundingBoxSize => _boundingBoxSize;

        // PORTED_RVA: 0x8be494c
        public IWorkbenchDescription WorkbenchDescription { get; }

        // PORTED_RVA: 0x8be4954
        public ITimeFuelWorkbenchDescription TimeFuelWorkbenchDescription { get; }

        // PORTED_RVA: 0x8be495c
        public IConsumableFuelWorkbenchDescription ConsumableFuelWorkbenchDescription { get; }

        // PORTED_RVA: 0x8be4964
        public Framework.Legacy.Core.Collection.IReadOnlyCollection<IInventoryDescription> InfoInventories => _infoInventories;

        // PORTED_RVA: 0x8bdd970
        public CharacterDescription(IDescriptionReader reader)
            : base(reader.Id)
        {
            _entity = reader.GetNode("entity").AsItem<IEntityDescription>("entities");
            _speed = reader.TryGetNode("speed").AsFloat(0f);
            _minSpeed = reader.TryGetNode("min_speed").AsFloat(0f);
            StealthSpeedModifier = reader.TryGetNode("stealth_speed_modifier").AsFloat(0f);
            SmoothStartTs = reader.TryGetNode("smooth_start_ts").AsLong(0L);
            SmoothStartStep = reader.TryGetNode("smooth_start_step").AsLong(100L);
            HasHealth = reader.TryGetNode("has_health").AsBool(true);
            _health = reader.TryGetNode("health").AsInt(0);
            _minMaxHealth = reader.TryGetNode("min_max_health").AsInt(_health);
            _armor = reader.TryGetNode("armor").AsInt(0);
            _radiationBackground = reader.TryGetNode("radiation_background").TryAsItem<IRadiationBackgroundDescription>("radiation_backgrounds");
            _isPlayer = reader.TryGetNode("is_player").AsBool(false);
            _obstacle = reader.TryGetNode("obstacle").Build<ICharacterObstacleDescription>();
            _obstacleRemoveOnDeath = reader.TryGetNode("obstacle_remove_on_death").AsBool(false);
            _behaviorTree = reader.TryGetNode("behavior_tree").AsString(string.Empty);
            _spellSelector = reader.TryGetNode("spell_selector").Build<ISpellSelectorDescription>();
            _aggroDistance = reader.TryGetNode("aggro_distance").AsFloat(0f);
            _spawnDistance = reader.TryGetNode("spawn_distance").AsFloat(0f);
            _followDistance = reader.TryGetNode("follow_distance").AsFloat(0f);
            _isAggro = reader.TryGetNode("is_aggro").AsBool(false);
            _aggroSearchCooldown = reader.TryGetNode("aggro_search_cooldown").AsLong(0L);
            _aggroRadius = reader.TryGetNode("aggro_radius").AsFloat(0f);
            AggroDirtyRadius = reader.TryGetNode("aggro_dirty_radius").AsFloat(0f);
            AggroStealthAngle = reader.TryGetNode("aggro_stealth_angle").AsFloat(0f);
            _aggroFilter = reader.TryGetNode("aggro_filter").TryAsItem<IEntityFilterDescription>("entity_filters");
            _firstAggroStartPoints = reader.TryGetNode("first_aggro_start_points").AsInt(0);
            _pathfindingSmoothCooldown = reader.TryGetNode("pathfinding_smooth_cooldown").AsLong(0L);
            _pathfindingRepathCooldown = reader.TryGetNode("pathfinding_repath_cooldown").AsLong(0L);
            _patrolSpeedModifier = reader.TryGetNode("patrol_speed_modifier").AsFloat(0f);
            ReadFloatMinMax(reader.TryGetNode("patrol_distance"), out _patrolMinDistance, out _patrolMaxDistance);
            _directedPatrolAngle = reader.TryGetNode("directed_patrol_angle").AsFloat(0f);
            ReadLongMinMax(reader.TryGetNode("patrol_await_time"), out _patrolAwaitMinTime, out _patrolAwaitMaxTime);
            _removeOnDeath = reader.TryGetNode("remove_on_death").AsBool(true);
            _stopOnDeath = reader.TryGetNode("stop_on_death").AsBool(false);
            _spells = new HashSet<string>(reader.TryGetNode("spells").TryAsStringList());
            _lootOnDeath = reader.TryGetNode("loot_on_death").AsBool(false);
            _lootCharacter = reader.TryGetNode("loot_character").AsString(null);
            _lootInventory = reader.TryGetNode("loot_inventory").AsString(null);
            _dropLoot = reader.TryGetNode("drop_loot").AsBool(false);
            _fromInventories = reader.TryGetNode("from_inventories").TryAsCollection<IInventoryDescription>("inventories");
            if (reader.TryGetNode("loot_items_id", out IDescriptionReader lootItemsIdReader))
            {
                _lootItems = lootItemsIdReader.AsItem<IInventoryItemBuildersDescription>("loot_items").Items;
            }
            else
            {
                _lootItems = reader.TryGetNode("loot_items").BuildArray<IInventoryItemBuilder>();
            }
            _lifetimeLimit = reader.TryGetNode("lifetime_limit").AsLong(0L);
            _emptyLifetimeLimit = reader.TryGetNode("empty_lifetime_limit").AsLong(0L);
            _bindByDamage = reader.TryGetNode("bind_by_damage").AsBool(false);
            _bindTime = reader.TryGetNode("bind_time").AsLong(0L);
            _attackDurabilityLoss = reader.TryGetNode("attack_durability_loss").Build<IDurabilityLossDescription>();
            _defenseDurabilityLoss = reader.TryGetNode("defense_durability_loss").Build<IDurabilityLossDescription>();
            DeathReason = reader.TryGetNode("death_reason").TryAsItem<IDeathReasonDescription>("death_reasons");
            EquipInventory = reader.TryGetNode("equip_inventory").AsString(null);
            _timeEffects = reader.TryGetNode("time_effects").TryAsCollection<ITimeEffectDescription>("time_effects");
            _deathrattleEffects = reader.TryGetNode("deathrattle_effects").BuildArray<IDeathrattleEffectDescription>();
            _isDestroyOnDrop = reader.TryGetNode("destroy_on_drop_probability", out IDescriptionReader destroyOnDropProbabilityReader);
            if (_isDestroyOnDrop)
            {
                _destroyOnDropProbability = destroyOnDropProbabilityReader.AsFloat();
            }
            if (reader.TryGetNode("item_drop", out IDescriptionReader itemDropReader))
            {
                _itemDrop = itemDropReader.Build<IItemDropDescription>();
            }
            _canBeStunned = reader.TryGetNode("can_be_stunned").AsBool(false);
            _shareAggroRadius = reader.TryGetNode("share_aggro_radius").AsFloat(0f);
            _shareAggroEntities = reader.TryGetNode("share_aggro_entities").TryAsCollection<IEntityDescription>("entities");
            _damageModifier = reader.TryGetNode("damage_modifier").Build<IDamageModifierDescription>();
            _hasEffects = reader.TryGetNode("has_effects").AsBool(false);
            WorkbenchDescription = reader.TryGetNode("workbench").TryAsItem<IWorkbenchDescription>("workbenches");
            TimeFuelWorkbenchDescription = reader.TryGetNode("time_fuel_workbench").TryAsItem<ITimeFuelWorkbenchDescription>("time_fuel_workbenches");
            ConsumableFuelWorkbenchDescription = reader.TryGetNode("consumable_fuel_workbench").TryAsItem<IConsumableFuelWorkbenchDescription>("consumable_fuel_workbenches");
            _itemsCollectionDescription = reader.TryGetNode("items_collection").TryAsItem<IItemsCollectionDescription>("items_collections");
            _infoInventories = reader.TryGetNode("info_inventories").TryAsCollection<IInventoryDescription>("inventories");
            if (reader.TryGetNode("gathering_resource", out IDescriptionReader gatheringResourceReader))
            {
                _gatheringResource = gatheringResourceReader.Build<IGatheringResourceDescription>();
            }
            IList<float> boundingBoxSize = reader.TryGetNode("bounding_box_size").TryAsFloatList();
            _boundingBoxSize = boundingBoxSize.Count < 2 ? Vector2D.Zero : new Vector2D(boundingBoxSize[0], boundingBoxSize[1]);
            _hasInventories = reader.TryGetNode("has_inventories").AsBool(false);
            _naturalNeeds = reader.TryGetNode("natural_needs").TryAsCollection<INaturalNeedDescription>("natural_needs");
            _isCollectingPoints = reader.TryGetNode("is_collecting_points").AsBool(false);
            _points = reader.TryGetNode("points").AsLong(0L);
            SilverReward = reader.TryGetNode("silver_reward").AsInt(0);
            SilverResource = reader.TryGetNode("silver_resource").TryAsItem<IResourceDescription>("resources");
            _isLootPartyBonusAvailable = reader.TryGetNode("is_loot_party_bonus_available").AsBool(true);
            _hasOwner = reader.TryGetNode("has_owner").AsBool(false);
            _battleEmptinessPoints = reader.TryGetNode("battle_emptiness_points").AsInt(0);
            HasHealthHistory = reader.TryGetNode("has_health_history").AsBool(false);
            _stealthCrits = reader.TryGetNode("stealth_crits").AsBool(false);
            StealthCritsDuration = reader.TryGetNode("stealth_crits_duration").AsLong(0L);
            DirtyLevelSettings = reader.TryGetNode("dirty_level_settings").Build<IDirtyLevelSettingsDescription>();
            NeedSendKillAnalytics = reader.TryGetNode("send_kill_analytics").AsBool(false);
            if (reader.Contains("quick_tournament"))
            {
                QuickTournament = reader.GetNode("quick_tournament").AsItem<IQuickTournamentDescription>("quick_tournaments");
                QuickTournamentPoints = reader.GetNode("quick_tournament_points").AsInt();
                QuickTournamentPointsEliteModifier = reader.TryGetNode("quick_tournament_points_elite_modifier").AsFloat(1f);
            }
            ContractOnDeath = reader.TryGetNode("contract_on_death").TryAsItem<IContractDescription>("contracts");
            HandsDamageTypeImmune = reader.TryGetNode("hands_damage_type_immune").AsBool(false);
            FurnitureReward = reader.TryGetNode("furniture_reward").TryAsItem<IFurnitureDescription>("furniture");
            SpellCastStartHidingBlockDuration = reader.TryGetNode("spell_cast_start_hiding_block_duration").AsLong(0L);
            SpellAffectHidingBlockDuration = reader.TryGetNode("spell_affect_hiding_block_duration").AsLong(0L);
            _usePvpBonusRewardAmountModifier = reader.TryGetNode("use_pvp_bonus_reward_amount_modifier").AsBool(false);
            LockTime = reader.TryGetNode("lock_time").AsLong(0L);
            FilterHiddenTargetsInSearch = reader.TryGetNode("filter_hidden_targets_in_search").AsBool(true);
            ArmorDamageReduction = reader.TryGetNode("armor_damage_reduction").AsBool(false);
            DefaultArmorDamageReduction = new global::Models.ArmorDamageReduction.ArmorDamageReduction(reader.TryGetNode("default_armor_damage_reduction").AsFloat(0.005f));
            PvpArmorDamageReduction = new global::Models.ArmorDamageReduction.ArmorDamageReduction(reader.TryGetNode("pvp_armor_damage_reduction").AsFloat(0.005f));
            _metrics = EnvironmentVariables.IsCheatEnabled
                ? (ICharacterDescriptionMetrics)CharacterDescriptionMetrics.Instance
                : EmptyCharacterDescriptionMetrics.Instance;
            DirectionalDamageBlockerDescription = new CharacterDirectionalDamageBlockerDescription(reader.TryGetNode("directional_damage_blocker"));
            if (reader.TryGetNode("location_triggers", out IDescriptionReader locationTriggersReader))
            {
                LocationTriggers = locationTriggersReader.BuildArray<CharacterLocationTriggersDescription>();
            }
            if (reader.TryGetNode("disable_obstacles_delay", out IDescriptionReader disableObstaclesDelayReader))
            {
                DisableObstaclesDelay = disableObstaclesDelayReader.AsLong();
            }
            CoopScore = reader.TryGetNode("coop_score").AsInt(0);
        }

        // PORTED_RVA: 0x8be40c8
        public void ModifySpeed(IEntity entity, bool isAdd, double speedModifier)
        {
            if (_speed <= 0f)
            {
                return;
            }
            IDoubleResource modifier = speedModifier > 0.0
                ? GetSpeedIncreaseModifier(entity)
                : GetSpeedDecreaseModifier(entity);
            modifier.Amount += isAdd ? speedModifier : -speedModifier;
        }

        // PORTED_RVA: 0x8be43d0
        public int GetMaxHealth(IEntity entity)
        {
            return _isPlayer ? (int)GetMaxHealthModel(entity).Value : _health;
        }

        // PORTED_RVA: 0x8be4494
        private ILong GetMaxHealthModel(IEntity entity)
        {
            return entity.Get<ILong>("max_health");
        }

        // PORTED_RVA: 0x8be4584
        public float GetSpeed(IEntity entity)
        {
            double increase = GetSpeedIncreaseModifier(entity).Amount;
            float decrease = (float)GetSpeedDecreaseModifier(entity).Amount;
            short resistance = GetStats(entity).SpeedDecreaseResistance.Value;
            float effectiveDecrease;
            if (resistance != 0)
            {
                effectiveDecrease = resistance > 99 ? 0f : decrease * (100 - resistance) * 0.01f;
            }
            else
            {
                effectiveDecrease = decrease;
            }
            return Math.Max(_speed * (effectiveDecrease + (float)increase + 1f), _minSpeed);
        }

        // PORTED_RVA: 0x8be4300
        private IDoubleResource GetSpeedIncreaseModifier(IEntity entity)
        {
            return entity.Get<IDoubleResource>("speed_inc_modifier");
        }

        // PORTED_RVA: 0x8be4230
        private IDoubleResource GetSpeedDecreaseModifier(IEntity entity)
        {
            return entity.Get<IDoubleResource>("speed_dec_modifier");
        }

        // PORTED_RVA: 0x8be496c
        public bool IsDead(IEntity entity)
        {
            return GetHealthResource(entity).Amount <= 0L;
        }

        // PORTED_RVA: 0x8be4af4
        public bool IsStunned(IEntity entity)
        {
            return _canBeStunned && GetStunnedModel(entity).Value != 0 && GetStunImmuneModel(entity).Value == 0;
        }

        // PORTED_RVA: 0x8be4dd4
        private bool IsPlayerActionBlocked(IEntity entity, string field)
        {
            return !_isPlayer || GetPlayerActionBlock(entity, field).Value != 0;
        }

        // PORTED_RVA: 0x8be4f6c
        public bool IsStealthInputBlocked(IEntity entity)
        {
            return IsPlayerActionBlocked(entity, "stealth_input_block");
        }

        // PORTED_RVA: 0x8be4fc4
        public bool IsInStealth(IEntity entity)
        {
            return _isPlayer && GetStealthState(entity).IsInStealth();
        }

        // PORTED_RVA: 0x8be515c
        public void MarkEnterStealth(IEntity entity)
        {
            GetStealthState(entity).MarkEnter();
        }

        // PORTED_RVA: 0x8be5208
        public void MarkLeaveStealth(IEntity entity)
        {
            GetStealthState(entity).MarkLeave();
        }

        // PORTED_RVA: 0x8be52b4
        public bool IsInBubble(IEntity entity)
        {
            return _isPlayer && GetBubbleModel(entity).Value > GetNow(entity);
        }

        // PORTED_RVA: 0x8be55e8
        public void SetBubble(IEntity entity, long ts)
        {
            ILong bubble = GetBubbleModel(entity);
            if (bubble.Value != ts)
            {
                bubble.Value = ts;
            }
        }

        // PORTED_RVA: 0x8be570c
        public void ClearBubble(IEntity entity)
        {
            SetBubble(entity, 0L);
        }

        // PORTED_RVA: 0x8be5714
        public void SetVelocityByDirection(IEntity entity, Vector2D direction)
        {
            float magnitude = Math.Min(direction.Magnitude, 1f);
            Vector2D velocity = direction.Normalized * magnitude;
            GetVelocity(entity).SetValue(velocity);
        }

        // PORTED_RVA: 0x8be593c
        public bool CheckSpell(ISpellDescription spell)
        {
            return _spells.Contains(spell.Id);
        }

        // PORTED_RVA: 0x8be538c
        private ILong GetBubbleModel(IEntity entity)
        {
            return entity.Get<ILong>("bubble");
        }

        // PORTED_RVA: 0x8be545c
        private long GetNow(IEntity entity)
        {
            return entity.Context.Timers.Now;
        }

        // PORTED_RVA: 0x8be4a24
        private IResource GetHealthResource(IEntity entity)
        {
            return entity.Get<IResource>("h");
        }

        // PORTED_RVA: 0x8be586c
        private IVector2Model GetVelocity(IEntity entity)
        {
            return entity.Get<IVector2Model>("v");
        }

        // PORTED_RVA: 0x8be4eb0
        private IByte GetPlayerActionBlock(IEntity entity, string field)
        {
            return entity.Get<IByte>(field);
        }

        // PORTED_RVA: 0x8be4c34
        private IByte GetStunnedModel(IEntity entity)
        {
            return entity.Get<IByte>("stunned");
        }

        // PORTED_RVA: 0x8be4d04
        private IByte GetStunImmuneModel(IEntity entity)
        {
            return entity.Get<IByte>("stun_immune");
        }

        // PORTED_RVA: 0x8be4838
        private IStats GetStats(IEntity entity)
        {
            return entity.Get<IStats>("stats");
        }

        // PORTED_RVA: 0x8be508c
        private IStealthState GetStealthState(IEntity entity)
        {
            return entity.Get<IStealthState>("stealth_state");
        }

        // PORTED_RVA: 0x8be3cbc
        private void ReadFloatMinMax(IDescriptionReader reader, out float min, out float max)
        {
            ReadMinMax(reader.TryAsFloatList(), out min, out max);
        }

        // PORTED_RVA: 0x8be3d9c
        private void ReadLongMinMax(IDescriptionReader reader, out long min, out long max)
        {
            ReadMinMax(reader.TryAsLongList(), out min, out max);
        }

        // PORTED_RVA: 0x65cbc6c
        private void ReadMinMax<T>(IList<T> minMaxList, out T min, out T max)
        {
            if (minMaxList.Count == 2)
            {
                min = minMaxList[0];
                max = minMaxList[1];
            }
            else
            {
                min = default;
                max = default;
            }
        }
    }
}
