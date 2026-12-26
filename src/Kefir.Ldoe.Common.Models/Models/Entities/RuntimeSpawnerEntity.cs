// PORTED_CLASS: Models.Entities.RuntimeSpawnerEntity
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Ecs.String;
using Models.Model.BoolModel;
using Models.Model.Int;
using Models.Model.LocationTriggers;
using Models.Model.Long;
using Models.Model.RuntimeSpawnerModel;
using Models.Model.SelectedRegularGridAgent;
using Models.Model.Transform;

namespace Models.Entities
{
    public class RuntimeSpawnerEntity : Entity<IEntityDescription>, IEntity, IDescribedModel<IEntityDescription>, IModel, IProperty, IIdentified, IDescribed<IEntityDescription>
    {
        private readonly ITransformModel Transform;
        private readonly ILong Period;
        private readonly ILong SpawnDelay;
        private readonly IBoolModel IsEnabled;
        private readonly IRuntimeSpawnerModel RuntimeSpawnerModel;
        private readonly ISelectedRegularGridAgent RegularGridAgent;
        private readonly IString LocationTrigger;
        private readonly ILong NextSpawnTime;
        private readonly LocationTriggersModel LocationTriggers;
        private readonly IInt SpawnsLimit;
        private readonly IBoolModel TriggerActivated;
        private readonly IInt SpawnsCounter;

        // PORTED_RVA: 0x8c2b73c
        public RuntimeSpawnerEntity(string id, IEntityDescription description, IEntityContext context)
            : base(id, description, context)
        {
            Transform = AddProperty(new TransformModel("t", this));
            Period = AddProperty(new Long("period", this));
            SpawnDelay = AddProperty(new Long("spawn_delay", this));
            IsEnabled = AddProperty(new BoolModel("b", this));
            RegularGridAgent = AddProperty(new SelectedRegularGridAgent("regular_grid_agent", this));
            LocationTrigger = AddProperty(new String("location_trigger", this, null));
            NextSpawnTime = AddProperty(new Long("next_spawn_time", this));
            LocationTriggers = AddProperty(new LocationTriggersModel("location_triggers", this));
            SpawnsLimit = AddProperty(new Int("spawns_limit", this));
            SpawnsCounter = AddProperty(new Int("spawns_counter", this));
            RuntimeSpawnerModel = AddProperty(new RuntimeSpawnerModel("runtime_spawner_model", this));
            TriggerActivated = AddProperty(new BoolModel("trigger_activated", this));
        }
    }
}
