// PORTED_CLASS: Models.Entities.EnemyEntity
using System.Collections.Generic;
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
using Framework.Legacy.Resource.Static;
using Models.Model.Aggro;
using Models.Model.BehaviorTreeMemory;
using Models.Model.BoolModel;
using Models.Model.Byte;
using Models.Model.CharacterDescription;
using Models.Model.DoubleResource;
using Models.Model.HealthHistory;
using Models.Model.HidingZoneInfo;
using Models.Model.Int;
using Models.Model.LocationTriggers;
using Models.Model.Long;
using Models.Model.RadiationBackground;
using Models.Model.SearchTarget;
using Models.Model.SelectedBattleAgent;
using Models.Model.SelectedEntitiesAgent;
using Models.Model.SelectedEntity;
using Models.Model.SelectedRegularGridAgent;
using Models.Model.SelectedSpellCastController;
using Models.Model.Spell;
using Models.Model.SpellSlot;
using Models.Model.SpellTarget;
using Models.Model.SpellTargetsSettingsDescription;
using Models.Model.State;
using Models.Model.Stats;
using Models.Model.TimeEffects;
using Models.Model.TimeEffectsCommands;
using Models.Model.Transform;
using Models.Model.Vector2Model;
using Models.NavigationGrid.NavGridRaycaster;

namespace Models.Entities
{
    public class EnemyEntity : Entity<IEntityDescription>, IEnemyEntity, IEntity, IDescribedModel<IEntityDescription>, IModel, IProperty, IIdentified, IDescribed<IEntityDescription>
    {
        private readonly IVector2Model Velocity;
        private readonly IBoolModel StopFlag;
        private readonly IBoolModel MovementInputInProcess;
        private readonly ISelectedEntitiesAgent EntitiesAgent;
        private readonly ISelectedRegularGridAgent RegularGridAgent;
        private readonly ISelectedBattleAgent BattleAgent;
        private readonly ILong Armor;
        private readonly IStats Stats;
        private readonly IDoubleResource SpeedIncModifier;
        private readonly IDoubleResource SpeedDecModifier;
        private readonly IModels<IState> States;
        private readonly ITimeEffectsCommands TimeEffectsCommands;
        private readonly IBehaviorTreeMemory BehaviorTreeMemory;
        private readonly IAggro Aggro;
        private readonly ISelectedEntity AggroProxyTarget;
        private readonly IBoolModel RemoveFlag;
        private readonly ILong Rage;
        private readonly ISelectedModel<IRadiationBackgroundDescription> RadiationBackground;
        private readonly ISearchTarget SearchTarget;
        private readonly ILong StealthCritsTs;
        private readonly IHidingZoneInfo HidingZoneInfo;
        private readonly LocationTriggersModel LocationTriggers;
        private readonly RaycasterModel Raycaster;

        // PORTED_RVA: 0x8c25bc4
        public ISelectedModel<ICharacterDescription> Character { get; }

        // PORTED_RVA: 0x8c25bcc
        public ITransformModel Transform { get; }

        // PORTED_RVA: 0x8c25bd4
        public IInt NavCell { get; }

        // PORTED_RVA: 0x8c25bdc
        public IByte NavNode { get; }

        // PORTED_RVA: 0x8c25be4
        public IResource Health { get; }

        // PORTED_RVA: 0x8c25bec
        public IHealthHistory HealthHistory { get; }

        // PORTED_RVA: 0x8c25bf4
        public ISelectedSpell SelectedSpell { get; }

        // PORTED_RVA: 0x8c25bfc
        public ISpellTarget SpellTarget { get; }

        // PORTED_RVA: 0x8c25c04
        public ISelectedSpellCastController SpellCastController { get; }

        // PORTED_RVA: 0x8c25c0c
        public IModels<ISpellSlot> SpellSlots { get; }

        // PORTED_RVA: 0x8c25c14
        public IByte Stunned { get; }

        // PORTED_RVA: 0x8c25c1c
        public IByte StunImmune { get; }

        // PORTED_RVA: 0x8c25c24
        public ITimeEffects TimeEffects { get; }

        // PORTED_RVA: 0x8c25c2c
        public IBoolModel QuickTournamentEliteFlag { get; }

        // PORTED_RVA: 0x8c24280
        public EnemyEntity(string id, IEntityDescription description, IEntityContext context)
            : base(id, description, context)
        {
            var references = context.References;
            var allKeysStrategy = new AllKeysStrategy();

            var characters = references.Get<ICharacterDescription>("characters");
            var resources = references.Get<IResourceDescription>("resources");
            var doubleResources = references.Get<IDoubleResourceDescription>("double_resources");
            var spellTargetsSettings = references.Get<ISpellTargetsSettingsDescription>("spell_targets_settings");
            var states = references.Get<IStateDescription>("states");
            var radiationBackgrounds = references.Get<IRadiationBackgroundDescription>("radiation_backgrounds");
            var spellSlots = references.Get<ISpellSlotDescription>("spell_slots");

            var healthDescription = resources.Get<IStaticResourceDescription>("health");
            var speedModifierDescription = doubleResources["speed_modifier"];
            var spellTargetsSettingDescription = spellTargetsSettings["default"];

            Character = AddProperty(new SelectedModel<ICharacterDescription>("d", this, characters));
            Transform = AddProperty(new TransformModel("t", this));
            NavCell = AddProperty(new Int("nav_cell", this));
            NavNode = AddProperty(new Byte("nav_node", this));
            Velocity = AddProperty(new Vector2Model("v", this));
            StopFlag = AddProperty(new BoolModel("s", this));
            MovementInputInProcess = AddProperty(new BoolModel("movement_input_in_process", this));
            EntitiesAgent = AddProperty(new SelectedEntitiesAgent("entities_agent", this));
            RegularGridAgent = AddProperty(new SelectedRegularGridAgent("regular_grid_agent", this));
            BattleAgent = AddProperty(new SelectedBattleAgent("battle_agent", this));
            Health = AddProperty(new StaticResource("h", this, healthDescription));
            Armor = AddProperty(new Long("armor", this));
            Stats = AddProperty(new Stats("stats", this));
            SpeedIncModifier = AddProperty(new DoubleResource("speed_inc_modifier", this, speedModifierDescription));
            SpeedDecModifier = AddProperty(new DoubleResource("speed_dec_modifier", this, speedModifierDescription));
            HealthHistory = AddProperty(new HealthHistory("hh", this));
            SelectedSpell = AddProperty(new SelectedSpell("sp", this));
            SpellTarget = AddProperty(new SpellTarget("st", this, spellTargetsSettingDescription));
            SpellCastController = AddProperty(new SelectedSpellCastController("spell_cast_controller", this));
            SpellSlots = AddProperty(new LazyModels<ISpellSlotDescription, ISpellSlot>("spell_slots", this, spellSlots, allKeysStrategy));
            var statesProxy = new ProxyCollection<IStateDescription>(states, new List<string> { "invulnerability" });
            States = AddProperty(new LazyModels<IStateDescription, IState>("sts", this, statesProxy, allKeysStrategy));
            Stunned = AddProperty(new Byte("stunned", this));
            StunImmune = AddProperty(new Byte("stun_immune", this));
            TimeEffects = AddProperty(new TimeEffects("time_effects", this));
            TimeEffectsCommands = AddProperty(new TimeEffectsCommands("time_effects_commands", this));
            BehaviorTreeMemory = AddProperty(new BehaviorTreeMemory("memory", this));
            Aggro = AddProperty(new Aggro("aggro", this));
            AggroProxyTarget = AddProperty(new SelectedEntity("aggro_proxy_target", this));
            RemoveFlag = AddProperty(new BoolModel("remove_flag", this));
            Rage = AddProperty(new Long("rage", this));
            RadiationBackground = AddProperty(new SelectedModel<IRadiationBackgroundDescription>("radiation_background", this, radiationBackgrounds));
            SearchTarget = AddProperty(new SearchTarget("search_target", this));
            QuickTournamentEliteFlag = AddProperty(new BoolModel("quick_tournament_elite_flag", this));
            StealthCritsTs = AddProperty(new Long("stealth_crits_ts", this));
            HidingZoneInfo = AddProperty(new HidingZoneInfo("hiding_zone_info", this));
            LocationTriggers = AddProperty(new LocationTriggersModel("location_triggers", this));
            Raycaster = AddProperty(new RaycasterModel("navgrid_raycaster", this));
        }
    }
}
