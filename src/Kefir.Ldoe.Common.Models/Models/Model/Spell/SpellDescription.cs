// PORTED_CLASS: Models.Model.Spell.SpellDescription
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Entity;
using Models.Model.CharacterDescription;
using Models.Model.DescriptionModel;
using Models.Model.SelectedBattleAgent;
using Models.Model.SpellCustomScripts;
using Models.Model.SpellEffect;
using Models.Model.SpellSlot;
using Models.Model.SpellTarget;
using Models.Model.SpellTargetFilter;
using Models.NavigationGrid.NavGridRaycaster;
using Models.SpellCast.ExecutionActions.Descriptions;
using Models.Utils;

namespace Models.Model.Spell
{
    public class SpellDescription : Identified, ISpellDescription
    {
        private readonly ISpellTargetDescription _target;
        private readonly ISpellTargetFilter _spellTargetFilter;
        private readonly ISpellTargetFilter _pvpSpellTargetFilter;
        private readonly IReadOnlyCollection<ISpellEffectDescription> _spellEffects;
        private readonly long _cooldown;
        private readonly float _range;
        private readonly float _sqrRange;
        private readonly bool _available;
        private readonly bool _wasteDurability;
        private readonly bool _isCustomDurabilityPrice;
        private readonly int _customDurabilityPrice;
        private readonly bool _castOnDead;
        private readonly bool _castOnSelf;
        private readonly string _aiUseType;
        private readonly long _aiPostcastOnInterruption;
        private readonly bool _stopMovementOnStart;
        private readonly long _precastTime;
        private readonly bool _precastMovementLock;
        private readonly bool _precastMoveInterrupts;
        private readonly bool _precastDamageInterrupts;
        private readonly bool _precastStopInterrupts;
        private readonly int _castTicksCount;
        private readonly long _castTickTime;
        private readonly bool _castInstantTick;
        private readonly bool _castMovementLock;
        private readonly bool _castMoveInterrupts;
        private readonly long _castMoveLockTime;
        private readonly bool _castDamageInterrupts;
        private readonly bool _castStopInterrupts;
        private readonly long _postcastTime;
        private readonly bool _postcastMovementLock;
        private readonly bool _postcastMoveInterrupts;
        private readonly bool _postcastDamageInterrupts;
        private readonly bool _postcastStopInterrupts;
        private readonly bool _checkGatheringResource;
        private readonly bool _checkGatheringTool;
        private readonly ISpellSlotDescription _spellSlot;
        private IReadOnlyCollection<ISpellExecutionActionDescription> CustomActions { get; }

        // PORTED_RVA: 0x8b5b208
        public bool CastOnSelf => _castOnSelf;

        // PORTED_RVA: 0x8b5bb54
        public long Cooldown => _cooldown;

        // PORTED_RVA: 0x8b5bb5c
        public ISpellTargetDescription SpellTarget => _target;

        // PORTED_RVA: 0x8b5bb64
        public ISpellTargetFilter SpellTargetFilter => _spellTargetFilter;

        // PORTED_RVA: 0x8b5bb6c
        public IReadOnlyCollection<ISpellEffectDescription> SpellEffects => _spellEffects;

        // PORTED_RVA: 0x8b5bb74
        public float Range => _range;

        // PORTED_RVA: 0x8b5bb7c
        public float SqrRange => _sqrRange;

        // PORTED_RVA: 0x8b5bb84
        public bool Available => _available;

        // PORTED_RVA: 0x8b5bb8c
        public bool IsAvailableOnHomeLocations { get; }

        // PORTED_RVA: 0x8b5bb94
        public bool StopMovementOnStart => _stopMovementOnStart;

        // PORTED_RVA: 0x8b5bb9c
        public long PrecastTime => _precastTime;

        // PORTED_RVA: 0x8b5bba4
        public bool PrecastMovementLock => _precastMovementLock;

        // PORTED_RVA: 0x8b5bbac
        public bool PrecastStealthLock { get; }

        // PORTED_RVA: 0x8b5bbb4
        public bool PrecastMoveInterrupts => _precastMoveInterrupts;

        // PORTED_RVA: 0x8b5bbbc
        public bool PrecastStopInterrupts => _precastStopInterrupts;

        // PORTED_RVA: 0x8b5bbc4
        public bool PrecastStealthInterrupts { get; }

        // PORTED_RVA: 0x8b5bbcc
        public int CastTicksCount => _castTicksCount;

        // PORTED_RVA: 0x8b5bbd4
        public long CastTickTime => _castTickTime;

        // PORTED_RVA: 0x8b5bbdc
        public bool CastInstantTick => _castInstantTick;

        // PORTED_RVA: 0x8b5bbe4
        public bool CastMovementLock => _castMovementLock;

        // PORTED_RVA: 0x8b5bbec
        public long CastMoveLockTime => _castMoveLockTime;

        // PORTED_RVA: 0x8b5bbf4
        public bool CastStealthLock { get; }

        // PORTED_RVA: 0x8b5bbfc
        public long CastStealthLockTime { get; }

        // PORTED_RVA: 0x8b5bc04
        public bool CastMoveInterrupts => _castMoveInterrupts;

        // PORTED_RVA: 0x8b5bc0c
        public bool CastStopInterrupts => _castStopInterrupts;

        // PORTED_RVA: 0x8b5bc14
        public bool CastStealthInterrupts { get; }

        // PORTED_RVA: 0x8b5bc1c
        public long PostcastTime => _postcastTime;

        // PORTED_RVA: 0x8b5bc24
        public bool PostcastMovementLock => _postcastMovementLock;

        // PORTED_RVA: 0x8b5bc2c
        public bool PostcastStealthLock { get; }

        // PORTED_RVA: 0x8b5bc34
        public bool PostcastMoveInterrupts => _postcastMoveInterrupts;

        // PORTED_RVA: 0x8b5bc3c
        public bool PostcastStopInterrupts => _postcastStopInterrupts;

        // PORTED_RVA: 0x8b5bc44
        public bool PostcastStealthInterrupts { get; }

        // PORTED_RVA: 0x8b5bc4c
        public ISpellSlotDescription SpellSlot => _spellSlot;

        // PORTED_RVA: 0x8b5bc54
        public bool CheckGatheringResource => _checkGatheringResource;

        // PORTED_RVA: 0x8b5bc5c
        public bool CheckGatheringTool => _checkGatheringTool;

        // PORTED_RVA: 0x8b5bc64
        public bool DropStealthOnPrecastStart { get; }

        // PORTED_RVA: 0x8b5bc6c
        public bool DropStealthOnPrecastEnd { get; }

        // PORTED_RVA: 0x8b5bc74
        public bool DropStealthOnFirstCastTick { get; }

        // PORTED_RVA: 0x8b5bc7c
        public bool CanCastInStealth { get; }

        // PORTED_RVA: 0x8b5bc84
        public bool CanCastWithoutStealth { get; }

        // PORTED_RVA: 0x8b5bc8c
        public bool IsBlockHiding { get; }

        // PORTED_RVA: 0x8b5bc94
        public ISpellCustomScriptDescription CustomScript { get; }

        // PORTED_RVA: 0x8b5bc9c
        public bool PrecastRotation { get; }

        // PORTED_RVA: 0x8b5bca4
        public bool CheckTargetVisible { get; }

        // PORTED_RVA: 0x8b57ca0
        public SpellDescription(IDescriptionReader reader)
            : base(reader.Id)
        {
            _target = reader.GetNode("target").AsItem<ISpellTargetDescription>("spell_targets");
            _spellTargetFilter = reader.TryGetNode("target_filter").Build<ISpellTargetFilter>();
            _pvpSpellTargetFilter = reader.Contains("pvp_target_filter")
                ? reader.TryGetNode("pvp_target_filter").Build<ISpellTargetFilter>()
                : null;
            _spellEffects = reader.TryGetNode("spell_effects").BuildArray<ISpellEffectDescription>();
            _cooldown = reader.TryGetNode("cooldown").AsLong(0L);
            _range = reader.GetNode("range").AsFloat();
            _sqrRange = _range * _range;
            _available = reader.TryGetNode("available").AsBool(false);
            IsAvailableOnHomeLocations = reader.TryGetNode("available_on_home_locations").AsBool(false);
            _wasteDurability = reader.TryGetNode("waste_durability").AsBool(false);
            _isCustomDurabilityPrice = reader.TryGetNode("custom_durability_price", out IDescriptionReader customDurabilityNode);
            if (_isCustomDurabilityPrice)
            {
                _customDurabilityPrice = customDurabilityNode.AsInt();
            }
            _castOnDead = reader.TryGetNode("cast_on_dead").AsBool(false);
            _castOnSelf = reader.TryGetNode("cast_on_self").AsBool(false);
            _aiPostcastOnInterruption = reader.TryGetNode("ai_postcast_on_interruption").AsLong(0L);
            _aiUseType = reader.TryGetNode("ai_use_type").AsString(string.Empty);
            _stopMovementOnStart = reader.TryGetNode("stop_movement_on_start").AsBool(true);
            _precastTime = reader.TryGetNode("precast_time").AsLong(0L);
            _precastMovementLock = reader.TryGetNode("precast_movement_lock").AsBool(false);
            PrecastStealthLock = reader.TryGetNode("precast_stealth_lock").AsBool(false);
            _precastMoveInterrupts = reader.TryGetNode("precast_move_interrupts").AsBool(true);
            _precastDamageInterrupts = reader.TryGetNode("precast_damage_interrupts").AsBool(false);
            _precastStopInterrupts = reader.TryGetNode("precast_stop_interrupts").AsBool(false);
            PrecastStealthInterrupts = reader.TryGetNode("precast_stealth_interrupts").AsBool(true);
            _castTicksCount = reader.TryGetNode("cast_ticks_count").AsInt(1);
            _castTickTime = reader.TryGetNode("cast_tick_time").AsLong(0L);
            _castInstantTick = reader.TryGetNode("cast_instant_tick").AsBool(false);
            _castMovementLock = reader.TryGetNode("cast_movement_lock").AsBool(false);
            CastStealthLock = reader.TryGetNode("cast_stealth_lock").AsBool(false);
            _castMoveInterrupts = reader.TryGetNode("cast_move_interrupts").AsBool(true);
            _castMoveLockTime = reader.TryGetNode("cast_move_lock_time").AsLong(0L);
            CastStealthLockTime = reader.TryGetNode("cast_stealth_lock_time").AsLong(0L);
            _castDamageInterrupts = reader.TryGetNode("cast_damage_interrupts").AsBool(false);
            _castStopInterrupts = reader.TryGetNode("cast_stop_interrupts").AsBool(false);
            CastStealthInterrupts = reader.TryGetNode("cast_stealth_interrupts").AsBool(true);
            _postcastTime = reader.TryGetNode("postcast_time").AsLong(0L);
            _postcastMovementLock = reader.TryGetNode("postcast_movement_lock").AsBool(false);
            PostcastStealthLock = reader.TryGetNode("postcast_stealth_lock").AsBool(false);
            _postcastMoveInterrupts = reader.TryGetNode("postcast_move_interrupts").AsBool(true);
            _postcastDamageInterrupts = reader.TryGetNode("postcast_damage_interrupts").AsBool(false);
            _postcastStopInterrupts = reader.TryGetNode("postcast_stop_interrupts").AsBool(false);
            PostcastStealthInterrupts = reader.TryGetNode("postcast_stealth_interrupts").AsBool(true);
            _spellSlot = reader.TryGetNode("spell_slot").TryAsItem<ISpellSlotDescription>("spell_slots");
            _checkGatheringResource = reader.TryGetNode("check_gathering_resource").AsBool(false);
            _checkGatheringTool = reader.TryGetNode("check_gathering_tool").AsBool(false);
            DropStealthOnPrecastStart = reader.TryGetNode("drop_stealth_on_precast_start").AsBool(false);
            DropStealthOnPrecastEnd = reader.TryGetNode("drop_stealth_on_precast_end").AsBool(false);
            DropStealthOnFirstCastTick = reader.TryGetNode("drop_stealth_on_first_cast_tick").AsBool(true);
            CanCastInStealth = reader.TryGetNode("can_cast_in_stealth").AsBool(true);
            CanCastWithoutStealth = reader.TryGetNode("can_cast_without_stealth").AsBool(true);
            IsBlockHiding = reader.TryGetNode("block_hiding").AsBool(true);
            CustomScript = reader.TryGetNode("custom_script").Build<ISpellCustomScriptDescription>();
            PrecastRotation = reader.TryGetNode("precast_rotation").AsBool(false);
            if (reader.TryGetNode("custom_actions", out IDescriptionReader customActionsNode))
            {
                CustomActions = customActionsNode.BuildArray<ISpellExecutionActionDescription>();
            }
            if (reader.TryGetNode("check_target_visible", out IDescriptionReader checkTargetVisibleNode))
            {
                CheckTargetVisible = checkTargetVisibleNode.AsBool();
            }
        }

        // PORTED_RVA: 0x8b5af68
        public bool CheckCooldown(IEntity entity, bool isClient)
        {
            if (_spellSlot == null)
            {
                return true;
            }
            return GetSpellSlots(entity)[_spellSlot.Id].CheckCooldown(isClient);
        }

        // PORTED_RVA: 0x8b5b210
        public bool CheckTarget(IEntity entity, IEntity targetEntity)
        {
            if (_castOnSelf && entity != targetEntity)
            {
                return false;
            }
            if (!CheckTargetFilter(entity, targetEntity))
            {
                return false;
            }
            ICharacterDescription targetDescription = GetCharacterDescription(targetEntity);
            if (!_castOnDead && targetDescription.IsDead(targetEntity))
            {
                return false;
            }
            return CheckTargetVisibility(entity, targetEntity);
        }

        // PORTED_RVA: 0x8b5b7b0
        public bool CheckTargetVisibility(IEntity entity, IEntity targetEntity)
        {
            if (!CheckTargetVisible)
            {
                return true;
            }
            RaycasterModel raycaster = entity.GetRaycaster();
            if (raycaster == null || !raycaster.IsValid())
            {
                return true;
            }
            return raycaster.CheckVisibility(entity, targetEntity);
        }

        // PORTED_RVA: 0x8b5b324
        private bool CheckTargetFilter(IEntity entity, IEntity targetEntity)
        {
            bool isPvp = entity.Get<ISelectedBattleAgent>("battle_agent").Value.BattleDescription.IsPvp;
            if (_spellTargetFilter.Check(targetEntity))
            {
                return true;
            }
            if (isPvp && _pvpSpellTargetFilter != null)
            {
                return _pvpSpellTargetFilter.Check(targetEntity);
            }
            return false;
        }

        // PORTED_RVA: 0x8b5b814
        public void SetSelected(IEntity entity, long startTs, long clientStartTs)
        {
            GetSelectedSpell(entity).Set(this, startTs, clientStartTs);
            if (_spellSlot != null)
            {
                GetSpellSlots(entity)[_spellSlot.Id].SetStartCast(_precastTime, _cooldown, startTs, clientStartTs);
            }
        }

        // PORTED_RVA: 0x8b5ba84
        private ISelectedSpell GetSelectedSpell(IEntity entity)
        {
            return entity.Get<ISelectedSpell>("sp");
        }

        // PORTED_RVA: 0x8b5b138
        private IModels<ISpellSlot> GetSpellSlots(IEntity entity)
        {
            return entity.Get<IModels<ISpellSlot>>("spell_slots");
        }

        // PORTED_RVA: 0x8b5b668
        private ICharacterDescription GetCharacterDescription(IEntity entity)
        {
            return entity.Get<IDescriptionModel<ICharacterDescription>>("d").Description;
        }
    }
}
