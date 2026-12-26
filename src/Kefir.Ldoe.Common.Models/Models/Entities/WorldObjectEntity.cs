// PORTED_CLASS: Models.Entities.WorldObjectEntity
using System.Collections.Generic;
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.References;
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
    public class WorldObjectEntity : Entity<IEntityDescription>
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
        private readonly IAggro Aggro;
        private readonly IBoolModel RemoveFlag;
        private readonly ILong Rage;
        private readonly ISelectedModel<IRadiationBackgroundDescription> RadiationBackground;
        private readonly ISearchTarget SearchTarget;
        private readonly LocationTriggersModel LocationTriggers;

        // PORTED_RVA: 0x8c41194
        public ISelectedModel<ICharacterDescription> Character { get; }

        // PORTED_RVA: 0x8c4119c
        public ITransformModel Transform { get; }

        // PORTED_RVA: 0x8c411a4
        public IInt NavCell { get; }

        // PORTED_RVA: 0x8c411ac
        public IByte NavNode { get; }

        // PORTED_RVA: 0x8c411b4
        public IResource Health { get; }

        // PORTED_RVA: 0x8c411bc
        public IHealthHistory HealthHistory { get; }

        // PORTED_RVA: 0x8c411c4
        public IModels<IState> States { get; }

        // PORTED_RVA: 0x8c411cc
        public ISelectedModel<IGridObstacleDescription> Obstacle { get; }

        // PORTED_RVA: 0x8c411d4
        public WorldObjectEntity(string id, IEntityDescription description, IEntityContext context) : base(id, description, context)
        {
            IReferences references = context.References;
            AllKeysStrategy allKeysStrategy = new AllKeysStrategy();

            Framework.Legacy.Core.Collection.IReadOnlyCollection<ICharacterDescription> characters = references.Get<ICharacterDescription>("characters");
            Framework.Legacy.Core.Collection.IReadOnlyCollection<IResourceDescription> resources = references.Get<IResourceDescription>("resources");
            Framework.Legacy.Core.Collection.IReadOnlyCollection<ISpellTargetsSettingsDescription> spellTargetsSettings = references.Get<ISpellTargetsSettingsDescription>("spell_targets_settings");
            Framework.Legacy.Core.Collection.IReadOnlyCollection<IStateDescription> states = references.Get<IStateDescription>("states");
            Framework.Legacy.Core.Collection.IReadOnlyCollection<IRadiationBackgroundDescription> radiationBackgrounds = references.Get<IRadiationBackgroundDescription>("radiation_backgrounds");
            Framework.Legacy.Core.Collection.IReadOnlyCollection<ISpellSlotDescription> spellSlots = references.Get<ISpellSlotDescription>("spell_slots");
            Framework.Legacy.Core.Collection.IReadOnlyCollection<IGridObstacleDescription> gridObstacles = references.Get<IGridObstacleDescription>("grid_obstacles");

            IStaticResourceDescription healthDescription = resources.Get<IStaticResourceDescription>("health");
            ISpellTargetsSettingsDescription defaultSpellTargetsSettings = spellTargetsSettings["default"];

            Character = AddProperty(new SelectedModel<ICharacterDescription>("d", this, characters));
            Transform = AddProperty(new TransformModel("t", this));
            NavCell = AddProperty(new Int("nav_cell", this, 0));
            NavNode = AddProperty(new Byte("nav_node", this));
            EntitiesAgent = AddProperty(new SelectedEntitiesAgent("entities_agent", this));
            RegularGridAgent = AddProperty(new SelectedRegularGridAgent("regular_grid_agent", this));
            BattleAgent = AddProperty(new SelectedBattleAgent("battle_agent", this));
            Health = AddProperty(new StaticResource("h", this, healthDescription));
            HealthHistory = AddProperty(new HealthHistory("hh", this));
            SelectedSpell = AddProperty(new SelectedSpell("sp", this));
            SpellTarget = AddProperty(new SpellTarget("st", this, defaultSpellTargetsSettings));
            SpellCastController = AddProperty(new SelectedSpellCastController("spell_cast_controller", this));
            SpellSlots = AddProperty(
                new LazyModels<ISpellSlotDescription, ISpellSlot>(
                    "spell_slots",
                    this,
                    new ProxyCollection<ISpellSlotDescription>(
                        spellSlots,
                        new List<string>
                        {
                            "special_0"
                        }),
                    allKeysStrategy));
            States = AddProperty(
                new LazyModels<IStateDescription, IState>(
                    "sts",
                    this,
                    new ProxyCollection<IStateDescription>(
                        states,
                        new List<string>
                        {
                            "invulnerability",
                            "activated"
                        }),
                    allKeysStrategy));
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
