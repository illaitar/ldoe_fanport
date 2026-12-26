// PORTED_CLASS: Models.Entities.ContainerDoorZombieBossEntity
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
using Models.Model.GridObstacleDescription;
using Models.Model.HealthHistory;
using Models.Model.Int;
using Models.Model.LocationTriggers;
using Models.Model.Long;
using Models.Model.RadiationBackground;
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

namespace Models.Entities
{
    public class ContainerDoorZombieBossEntity : Entity<IEntityDescription>, IContainerDoorZombieBossEntity, IEntity, IDescribedModel<IEntityDescription>, IModel, IProperty, IIdentified, IDescribed<IEntityDescription>
    {
        private readonly ISelectedEntitiesAgent EntitiesAgent;
        private readonly ISelectedRegularGridAgent RegularGridAgent;
        private readonly ISelectedBattleAgent BattleAgent;
        private readonly ISelectedSpell SelectedSpell;
        private readonly ISpellTarget SpellTarget;
        private readonly ISelectedSpellCastController SpellCastController;
        private readonly IModels<ISpellSlot> SpellSlots;
        private readonly IModels<IState> States;
        private readonly ITimeEffects TimeEffects;
        private readonly ITimeEffectsCommands TimeEffectsCommands;
        private readonly IBehaviorTreeMemory BehaviorTreeMemory;
        private readonly IAggro Aggro;
        private readonly IBoolModel RemoveFlag;
        private readonly ILong Rage;
        private readonly ISelectedModel<IRadiationBackgroundDescription> RadiationBackground;
        private readonly ISearchTarget SearchTarget;
        private readonly LocationTriggersModel LocationTriggers;

        // PORTED_RVA: 0x8c23bdc
        public ISelectedModel<ICharacterDescription> Character { get; }

        // PORTED_RVA: 0x8c23be4
        public ITransformModel Transform { get; }

        // PORTED_RVA: 0x8c23bec
        public IInt NavCell { get; }

        // PORTED_RVA: 0x8c23bf4
        public IByte NavNode { get; }

        // PORTED_RVA: 0x8c23bfc
        public IResource Health { get; }

        // PORTED_RVA: 0x8c23c04
        public IHealthHistory HealthHistory { get; }

        // PORTED_RVA: 0x8c23c0c
        public ISelectedModel<IGridObstacleDescription> Obstacle { get; }

        // PORTED_RVA: 0x8c2275c
        public ContainerDoorZombieBossEntity(string id, IEntityDescription description, IEntityContext context)
            : base(id, description, context)
        {
            var references = context.References;
            var allKeysStrategy = new AllKeysStrategy();

            var characters = references.Get<ICharacterDescription>("characters");
            var resources = references.Get<IResourceDescription>("resources");
            var spellTargetsSettings = references.Get<ISpellTargetsSettingsDescription>("spell_targets_settings");
            var states = references.Get<IStateDescription>("states");
            var radiationBackgrounds = references.Get<IRadiationBackgroundDescription>("radiation_backgrounds");
            var spellSlots = references.Get<ISpellSlotDescription>("spell_slots");
            var gridObstacles = references.Get<IGridObstacleDescription>("grid_obstacles");

            var healthDescription = resources.Get<IStaticResourceDescription>("health");
            var spellTargetsSettingDescription = spellTargetsSettings["default"];

            Character = AddProperty(new SelectedModel<ICharacterDescription>("d", this, characters));
            Transform = AddProperty(new TransformModel("t", this));
            NavCell = AddProperty(new Int("nav_cell", this));
            NavNode = AddProperty(new Byte("nav_node", this));
            EntitiesAgent = AddProperty(new SelectedEntitiesAgent("entities_agent", this));
            RegularGridAgent = AddProperty(new SelectedRegularGridAgent("regular_grid_agent", this));
            BattleAgent = AddProperty(new SelectedBattleAgent("battle_agent", this));
            Health = AddProperty(new StaticResource("h", this, healthDescription));
            HealthHistory = AddProperty(new HealthHistory("hh", this));
            SelectedSpell = AddProperty(new SelectedSpell("sp", this));
            SpellTarget = AddProperty(new SpellTarget("st", this, spellTargetsSettingDescription));
            SpellCastController = AddProperty(new SelectedSpellCastController("spell_cast_controller", this));
            var spellSlotsProxy = new ProxyCollection<ISpellSlotDescription>(spellSlots, new List<string> { "special_0" });
            SpellSlots = AddProperty(new LazyModels<ISpellSlotDescription, ISpellSlot>("spell_slots", this, spellSlotsProxy, allKeysStrategy));
            var statesProxy = new ProxyCollection<IStateDescription>(states, new List<string> { "invulnerability" });
            States = AddProperty(new LazyModels<IStateDescription, IState>("sts", this, statesProxy, allKeysStrategy));
            TimeEffects = AddProperty(new TimeEffects("time_effects", this));
            TimeEffectsCommands = AddProperty(new TimeEffectsCommands("time_effects_commands", this));
            BehaviorTreeMemory = AddProperty(new BehaviorTreeMemory("memory", this));
            Aggro = AddProperty(new Aggro("aggro", this));
            RemoveFlag = AddProperty(new BoolModel("remove_flag", this));
            Rage = AddProperty(new Long("rage", this));
            RadiationBackground = AddProperty(new SelectedModel<IRadiationBackgroundDescription>("radiation_background", this, radiationBackgrounds));
            Obstacle = AddProperty(new SelectedModel<IGridObstacleDescription>("obstacle", this, gridObstacles));
            SearchTarget = AddProperty(new SearchTarget("search_target", this));
            LocationTriggers = AddProperty(new LocationTriggersModel("location_triggers", this));
        }
    }
}
