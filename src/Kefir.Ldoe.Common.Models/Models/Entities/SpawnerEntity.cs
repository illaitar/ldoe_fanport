// PORTED_CLASS: Models.Entities.SpawnerEntity
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.Model;
using Models.Model.SelectedBattleAgent;
using Models.Model.SelectedEntitiesAgent;
using Models.Model.SpawnerDescription;
using Models.SpawnPoints;

namespace Models.Entities
{
    public class SpawnerEntity : Entity<IEntityDescription>, IEntity, IDescribedModel<IEntityDescription>, IModel, IProperty, IIdentified, IDescribed<IEntityDescription>
    {
        private readonly ISelectedModel<ISpawnerDescription> Character;
        private readonly ISelectedEntitiesAgent EntitiesAgent;
        private readonly ISelectedBattleAgent BattleAgent;
        private readonly ISpawnPoints SpawnPoints;

        // PORTED_RVA: 0x8c2e9c8
        public SpawnerEntity(string id, IEntityDescription description, IEntityContext context) : base(id, description, context)
        {
            IReadOnlyCollection<ISpawnerDescription> spawners = context.References.Get<ISpawnerDescription>("spawners");

            Character = AddProperty(new SelectedModel<ISpawnerDescription>("d", this, spawners));
            EntitiesAgent = AddProperty(new SelectedEntitiesAgent("entities_agent", this));
            BattleAgent = AddProperty(new SelectedBattleAgent("battle_agent", this));
            SpawnPoints = AddProperty(new SpawnPoints.SpawnPoints("spawn_points", this));
        }
    }
}
