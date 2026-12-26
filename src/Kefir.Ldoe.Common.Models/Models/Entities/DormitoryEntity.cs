// PORTED_CLASS: Models.Entities.DormitoryEntity
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Ecs.Strategy;
using Models.Model.BoolModel;
using Models.Model.ChatMessages;
using Models.Model.ClusterDescription;
using Models.Model.DormitoryMembers;
using Models.Model.HubPlayersBattleData;
using Models.Model.Long;
using Models.Model.MapPoint;
using Models.Model.StringSetModel;

namespace Models.Entities
{
    public class DormitoryEntity : Entity<IEntityDescription>, IDormitoryEntity, IEntity, IDescribedModel<IEntityDescription>, IModel, IProperty, IIdentified, IDescribed<IEntityDescription>
    {
        private readonly ISelectedModel<IClusterDescription> Cluster;
        private readonly IBoolModel IsTest;
        private readonly IHubPlayersBattleData PlayersBattleData;
        private readonly IStringSetModel Leaving;
        private readonly ILong MigrationVersion;

        // PORTED_RVA: 0x8c24268
        public IDormitoryMembers Members { get; }

        // PORTED_RVA: 0x8c24270
        public IChatMessages Chat { get; }

        // PORTED_RVA: 0x8c24278
        public IModels<IMapPoint> MapPoints { get; }

        // PORTED_RVA: 0x8c23c14
        public DormitoryEntity(string id, IEntityDescription description, IEntityContext context)
            : base(id, description, context)
        {
            var allKeysStrategy = new AllKeysStrategy();
            var references = context.References;
            var mapPoints = references.Get<IMapPointDescription>("map_points");
            var clusters = references.Get<IClusterDescription>("clusters");

            Cluster = AddProperty(new SelectedModel<IClusterDescription>("cluster", this, clusters));
            Members = AddProperty(new DormitoryMembers("members", this));
            Chat = AddProperty(new ChatMessages("chat", this));
            MapPoints = AddProperty(new LazyModels<IMapPointDescription, IMapPoint>("map_points", this, mapPoints, allKeysStrategy));
            IsTest = AddProperty(new BoolModel("is_test", this));
            PlayersBattleData = AddProperty(new HubPlayersBattleData("players_battle_data", this));
            Leaving = AddProperty(new StringSetModel("leaving", this));
            MigrationVersion = AddProperty(new Long("migration_version", this));
        }
    }
}
