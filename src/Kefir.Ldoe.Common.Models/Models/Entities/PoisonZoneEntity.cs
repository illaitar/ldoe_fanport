// PORTED_CLASS: Models.Entities.PoisonZoneEntity
using System.Collections.Generic;
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Ecs.Resource;
using Framework.Legacy.Ecs.Strategy;
using Framework.Legacy.Ecs.String;
using Framework.Legacy.Resource.Static;
using Models.Model.BehaviorTreeMemory;
using Models.Model.BoolModel;
using Models.Model.CharacterDescription;
using Models.Model.HealthHistory;
using Models.Model.LocationTriggers;
using Models.Model.Long;
using Models.Model.SearchTarget;
using Models.Model.SelectedBattleAgent;
using Models.Model.SelectedEntitiesAgent;
using Models.Model.SelectedRegularGridAgent;
using Models.Model.SelectedSpellCastController;
using Models.Model.Spell;
using Models.Model.SpellSlot;
using Models.Model.SpellTarget;
using Models.Model.SpellTargetsSettingsDescription;
using Models.Model.State;
using Models.Model.TimeEffects;
using Models.Model.TimeEffectsCommands;
using Models.Model.Transform;
using Models.Model.Vector2Model;

namespace Models.Entities
{
    public class PoisonZoneEntity : Entity<IEntityDescription>
    {
        private readonly ISelectedEntitiesAgent EntitiesAgent;
        private readonly ISelectedRegularGridAgent RegularGridAgent;
        private readonly ISelectedBattleAgent BattleAgent;
        private readonly ISelectedSpell SelectedSpell;
        private readonly ISpellTarget SpellTarget;
        private readonly ISelectedSpellCastController SpellCastController;
        private readonly IModels<ISpellSlot> SpellSlots;
        private readonly ITimeEffects TimeEffects;
        private readonly ITimeEffectsCommands TimeEffectsCommands;
        private readonly IBehaviorTreeMemory BehaviorTreeMemory;
        private readonly IBoolModel RemoveFlag;
        private readonly ISearchTarget SearchTarget;
        private readonly LocationTriggersModel LocationTriggers;
        private readonly IString LocationTrigger;
        private readonly ILong DamagePeriod;
        private readonly ILong ActivateDelay;
        private readonly ILong NextDamageTickTs;

        // PORTED_RVA: 0x8c278c8
        public ISelectedModel<ICharacterDescription> Character { get; }

        // PORTED_RVA: 0x8c278d0
        public ITransformModel Transform { get; }

        // PORTED_RVA: 0x8c278d8
        public IResource Health { get; }

        // PORTED_RVA: 0x8c278e0
        public IHealthHistory HealthHistory { get; }

        // PORTED_RVA: 0x8c278e8
        public IModels<IState> States { get; }

        // PORTED_RVA: 0x8c278f0
        public IVector2Model BoxSize { get; }

        // PORTED_RVA: 0x8c278f8
        public ILong FillingTime { get; }

        // PORTED_RVA: 0x8c27900
        public ILong FillingEndTs { get; }

        // PORTED_RVA: 0x8c27908
        public PoisonZoneEntity(string id, IEntityDescription description, IEntityContext context)
            : base(id, description, context)
        {
            var references = context.References;
            var allKeysStrategy = new AllKeysStrategy();

            var characters = references.Get<ICharacterDescription>("characters");
            var resources = references.Get<IResourceDescription>("resources");
            var spellTargetsSettings = references.Get<ISpellTargetsSettingsDescription>("spell_targets_settings");
            var states = references.Get<IStateDescription>("states");
            var spellSlots = references.Get<ISpellSlotDescription>("spell_slots");

            var healthDescription = resources.Get<IStaticResourceDescription>("health");
            var spellTargetsSettingDescription = spellTargetsSettings["default"];

            Character = AddProperty(new SelectedModel<ICharacterDescription>("d", this, characters));
            Transform = AddProperty(new TransformModel("t", this));
            Health = AddProperty(new StaticResource("h", this, healthDescription));
            HealthHistory = AddProperty(new HealthHistory("hh", this));
            EntitiesAgent = AddProperty(new SelectedEntitiesAgent("entities_agent", this));
            RegularGridAgent = AddProperty(new SelectedRegularGridAgent("regular_grid_agent", this));
            BattleAgent = AddProperty(new SelectedBattleAgent("battle_agent", this));
            SelectedSpell = AddProperty(new SelectedSpell("sp", this));
            SpellTarget = AddProperty(new SpellTarget("st", this, spellTargetsSettingDescription));
            SpellCastController = AddProperty(new SelectedSpellCastController("spell_cast_controller", this));
            var spellSlotsProxy = new ProxyCollection<ISpellSlotDescription>(spellSlots, new List<string> { "special_0" });
            SpellSlots = AddProperty(new LazyModels<ISpellSlotDescription, ISpellSlot>("spell_slots", this, spellSlotsProxy, allKeysStrategy));
            var statesProxy = new ProxyCollection<IStateDescription>(states, new List<string> { "invulnerability", "activated" });
            States = AddProperty(new LazyModels<IStateDescription, IState>("sts", this, statesProxy, allKeysStrategy));
            TimeEffects = AddProperty(new TimeEffects("time_effects", this));
            TimeEffectsCommands = AddProperty(new TimeEffectsCommands("time_effects_commands", this));
            BehaviorTreeMemory = AddProperty(new BehaviorTreeMemory("memory", this));
            RemoveFlag = AddProperty(new BoolModel("remove_flag", this));
            SearchTarget = AddProperty(new SearchTarget("search_target", this));
            LocationTriggers = AddProperty(new LocationTriggersModel("location_triggers", this));
            BoxSize = AddProperty(new Vector2Model("bs", this));
            LocationTrigger = AddProperty(new Framework.Legacy.Ecs.String.String("lt", this, null));
            ActivateDelay = AddProperty(new Long("ad", this));
            DamagePeriod = AddProperty(new Long("dp", this));
            FillingTime = AddProperty(new Long("ft", this));
            FillingEndTs = AddProperty(new Long("fe", this));
            NextDamageTickTs = AddProperty(new Long("ld", this));
        }
    }
}
