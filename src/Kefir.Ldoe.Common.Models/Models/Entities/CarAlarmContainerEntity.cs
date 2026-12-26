// PORTED_CLASS: Models.Entities.CarAlarmContainerEntity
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
using Models.Model.BoolModel;
using Models.Model.Byte;
using Models.Model.CarAlarmModel;
using Models.Model.CharacterDescription;
using Models.Model.GridObstacleDescription;
using Models.Model.HealthHistory;
using Models.Model.Int;
using Models.Model.Inventories;
using Models.Model.Inventory;
using Models.Model.LocationTriggers;
using Models.Model.Long;
using Models.Model.RadiationBackground;
using Models.Model.SelectedBattleAgent;
using Models.Model.SelectedEntitiesAgent;
using Models.Model.SelectedRegularGridAgent;
using Models.Model.State;
using Models.Model.Stats;
using Models.Model.TimeEffects;
using Models.Model.TimeEffectsCommands;
using Models.Model.Transform;

namespace Models.Entities
{
    internal class CarAlarmContainerEntity : Entity<IEntityDescription>, ICarAlarmContainerEntity, IEntity, IDescribedModel<IEntityDescription>, IModel, IProperty, IIdentified, IDescribed<IEntityDescription>
    {
        private readonly IInventories Inventories;
        private readonly ISelectedEntitiesAgent EntitiesAgent;
        private readonly ISelectedRegularGridAgent RegularGridAgent;
        private readonly ISelectedBattleAgent BattleAgent;
        private readonly IStats Stats;
        private readonly ITimeEffects TimeEffects;
        private readonly ITimeEffectsCommands TimeEffectsCommands;
        private readonly IAggro Aggro;
        private readonly ISelectedModel<IRadiationBackgroundDescription> RadiationBackground;
        private readonly IBoolModel AlarmEnabled;
        private readonly ICarAlarmModel CarAlarmModel;
        private readonly LocationTriggersModel LocationTriggers;

        // PORTED_RVA: 0x8c1f9fc
        public ISelectedModel<ICharacterDescription> Character { get; }

        // PORTED_RVA: 0x8c1fa04
        public ITransformModel Transform { get; }

        // PORTED_RVA: 0x8c1fa0c
        public IInt NavCell { get; }

        // PORTED_RVA: 0x8c1fa14
        public IByte NavNode { get; }

        // PORTED_RVA: 0x8c1fa1c
        public ISelectedModel<IGridObstacleDescription> Obstacle { get; }

        // PORTED_RVA: 0x8c1fa24
        public IResource Health { get; }

        // PORTED_RVA: 0x8c1fa2c
        public IHealthHistory HealthHistory { get; }

        // PORTED_RVA: 0x8c1fa34
        public IModels<IState> States { get; }

        // PORTED_RVA: 0x8c1fa3c
        public ILong AlarmTs { get; }

        // PORTED_RVA: 0x8c1e7b0
        public CarAlarmContainerEntity(string id, IEntityDescription description, IEntityContext context)
            : base(id, description, context)
        {
            var references = context.References;
            var allKeysStrategy = new AllKeysStrategy();

            var characters = references.Get<ICharacterDescription>("characters");
            var resources = references.Get<IResourceDescription>("resources");
            var inventories = references.Get<IInventoryDescription>("inventories");
            var states = references.Get<IStateDescription>("states");
            var radiationBackgrounds = references.Get<IRadiationBackgroundDescription>("radiation_backgrounds");
            var gridObstacles = references.Get<IGridObstacleDescription>("grid_obstacles");
            var healthDescription = resources.Get<IStaticResourceDescription>("health");

            Character = AddProperty(new SelectedModel<ICharacterDescription>("d", this, characters));
            var inventoriesProxy = new ProxyCollection<IInventoryDescription>(inventories, new List<string> { "chest" });
            Inventories = AddProperty(new Inventories("inventories", this, inventoriesProxy, allKeysStrategy));
            Transform = AddProperty(new TransformModel("t", this));
            NavCell = AddProperty(new Int("nav_cell", this));
            NavNode = AddProperty(new Byte("nav_node", this));
            Obstacle = AddProperty(new SelectedModel<IGridObstacleDescription>("obstacle", this, gridObstacles));
            EntitiesAgent = AddProperty(new SelectedEntitiesAgent("entities_agent", this));
            RegularGridAgent = AddProperty(new SelectedRegularGridAgent("regular_grid_agent", this));
            BattleAgent = AddProperty(new SelectedBattleAgent("battle_agent", this));
            Health = AddProperty(new StaticResource("h", this, healthDescription));
            Stats = AddProperty(new Stats("stats", this));
            HealthHistory = AddProperty(new HealthHistory("hh", this));
            var statesProxy = new ProxyCollection<IStateDescription>(states, new List<string> { "invulnerability", "locked" });
            States = AddProperty(new LazyModels<IStateDescription, IState>("sts", this, statesProxy, allKeysStrategy));
            TimeEffects = AddProperty(new TimeEffects("time_effects", this));
            TimeEffectsCommands = AddProperty(new TimeEffectsCommands("time_effects_commands", this));
            Aggro = AddProperty(new Aggro("aggro", this));
            RadiationBackground = AddProperty(new SelectedModel<IRadiationBackgroundDescription>("radiation_background", this, radiationBackgrounds));
            AlarmTs = AddProperty(new Long("alarm_ts", this));
            AlarmEnabled = AddProperty(new BoolModel("alarm_enabled", this));
            CarAlarmModel = AddProperty(new CarAlarmModel("car_alarm_model", this));
            LocationTriggers = AddProperty(new LocationTriggersModel("location_triggers", this));
        }
    }
}
