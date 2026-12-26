// PORTED_CLASS: Models.Entities.ResourceNodeEntity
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
using Models.Model.BoolModel;
using Models.Model.Byte;
using Models.Model.CharacterDescription;
using Models.Model.GridObstacleDescription;
using Models.Model.HealthHistory;
using Models.Model.Int;
using Models.Model.LocationTriggers;
using Models.Model.SelectedBattleAgent;
using Models.Model.SelectedEntitiesAgent;
using Models.Model.State;
using Models.Model.Transform;

namespace Models.Entities
{
    public class ResourceNodeEntity : Entity<IEntityDescription>, IResourceNodeEntity, IEntity, IDescribedModel<IEntityDescription>, IModel, IProperty, IIdentified, IDescribed<IEntityDescription>
    {
        private readonly ISelectedEntitiesAgent EntitiesAgent;
        private readonly ISelectedBattleAgent BattleAgent;
        private readonly IModels<IState> States;
        private readonly IBoolModel RemoveFlag;
        private readonly LocationTriggersModel LocationTriggers;

        // PORTED_RVA: 0x8c2b030
        public ISelectedModel<ICharacterDescription> Character { get; }

        // PORTED_RVA: 0x8c2b038
        public ITransformModel Transform { get; }

        // PORTED_RVA: 0x8c2b040
        public IInt NavCell { get; }

        // PORTED_RVA: 0x8c2b048
        public IByte NavNode { get; }

        // PORTED_RVA: 0x8c2b050
        public ISelectedModel<IGridObstacleDescription> Obstacle { get; }

        // PORTED_RVA: 0x8c2b058
        public IResource Health { get; }

        // PORTED_RVA: 0x8c2b060
        public IHealthHistory HealthHistory { get; }

        // PORTED_RVA: 0x8c2b068
        public IBoolModel QuickTournamentEliteFlag { get; }

        // PORTED_RVA: 0x8c2a578
        public ResourceNodeEntity(string id, IEntityDescription description, IEntityContext context)
            : base(id, description, context)
        {
            var references = context.References;
            var allKeysStrategy = new AllKeysStrategy();

            var characters = references.Get<ICharacterDescription>("characters");
            var resources = references.Get<IResourceDescription>("resources");
            var gridObstacles = references.Get<IGridObstacleDescription>("grid_obstacles");
            var states = references.Get<IStateDescription>("states");
            var healthDescription = resources.Get<IStaticResourceDescription>("health");

            Character = AddProperty(new SelectedModel<ICharacterDescription>("d", this, characters));
            Transform = AddProperty(new TransformModel("t", this));
            NavCell = AddProperty(new Int("nav_cell", this));
            NavNode = AddProperty(new Byte("nav_node", this));
            Obstacle = AddProperty(new SelectedModel<IGridObstacleDescription>("obstacle", this, gridObstacles));
            EntitiesAgent = AddProperty(new SelectedEntitiesAgent("entities_agent", this));
            BattleAgent = AddProperty(new SelectedBattleAgent("battle_agent", this));
            Health = AddProperty(new StaticResource("h", this, healthDescription));
            HealthHistory = AddProperty(new HealthHistory("hh", this));
            States = AddProperty(new LazyModels<IStateDescription, IState>("sts", this, states, allKeysStrategy));
            RemoveFlag = AddProperty(new BoolModel("remove_flag", this));
            QuickTournamentEliteFlag = AddProperty(new BoolModel("quick_tournament_elite_flag", this));
            LocationTriggers = AddProperty(new LocationTriggersModel("location_triggers", this));
        }
    }
}
