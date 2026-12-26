// PORTED_CLASS: Models.Entities.BattleWorldEntity
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Ecs.Random;
using Framework.Legacy.Ecs.Strategy;
using Models.Model.BattleCharacters;
using Models.Model.Bikes;
using Models.Model.BikesSettingsDescription;
using Models.Model.BuilderLimit;
using Models.Model.BuilderRoomDescription;
using Models.Model.BuilderRooms;
using Models.Model.FurnitureDescription;
using Models.Model.Int;
using Models.Model.Location;
using Models.Model.Long;
using Models.Model.ProceduralLocation;
using Models.Model.PvpKills;
using Models.Model.PvpSpawnPointIndexes;
using Models.Model.StallDescription;
using Models.Model.Stalls;
using Models.Model.StringDualDictionary;
using Models.Model.Tag;

namespace Models.Entities
{
    public class BattleWorldEntity : Entity<IEntityDescription>, IBattleWorldEntity, IEntity, IDescribedModel<IEntityDescription>, IModel, IProperty, IIdentified, IDescribed<IEntityDescription>
    {
        private readonly ISelectedModel<ILocationDescription> Location;
        private readonly ISelectedModel<IProceduralLocationDescription> ProceduralLocation;
        private readonly ILong ProceduralSeed;
        private readonly ILong ProceduralEntitiesIndex;
        private readonly IModels<IBuilderLimit> BuilderLimits;
        private readonly IPvpSpawnPointIndexes PvpSpawnPointIndexes;

        // PORTED_RVA: 0x8c1e10c
        public IRandom Random { get; }

        // PORTED_RVA: 0x8c1e114
        public IBattleCharacters Tags { get; }

        // PORTED_RVA: 0x8c1e11c
        public ILong Popularity { get; }

        // PORTED_RVA: 0x8c1e124
        public ILong PopularityClanBoostTs { get; }

        // PORTED_RVA: 0x8c1e12c
        public IInt BoostVisitorsCount { get; }

        // PORTED_RVA: 0x8c1e134
        public IInt BuilderGrade { get; }

        // PORTED_RVA: 0x8c1e13c
        public IBuilderRooms BuilderRooms { get; }

        // PORTED_RVA: 0x8c1e144
        public IInt ApartmentLikes { get; }

        // PORTED_RVA: 0x8c1e14c
        public IStringDualDictionary PlayersIndexes { get; }

        // PORTED_RVA: 0x8c1e154
        public IStalls Stalls { get; }

        // PORTED_RVA: 0x8c1e15c
        public IBikes Bikes { get; }

        // PORTED_RVA: 0x8c1e164
        public IPvpKills PvpKills { get; }

        // PORTED_RVA: 0x8c1d088
        public BattleWorldEntity(string id, IEntityDescription description, IEntityContext context)
            : base(id, description, context)
        {
            var allKeysStrategy = new AllKeysStrategy();
            var references = context.References;
            var locations = references.Get<ILocationDescription>("locations");
            var proceduralLocations = references.Get<IProceduralLocationDescription>("procedural_locations");
            var randoms = references.Get<IRandomDescription>("randoms");
            var tags = references.Get<ITagDescription>("tags");
            var stalls = references.Get<IStallDescription>("stalls");
            var bikesSettings = references.Get<IBikesSettingsDescription>("bikes_settings");
            var furniture = references.Get<IFurnitureDescription>("furniture");
            var builderRooms = references.Get<IBuilderRoomDescription>("builder_rooms");

            var randomDescription = randoms["common"];
            var tagDescription = tags["0"];
            var stallDescription = stalls["0"];
            var bikesSettingsDescription = bikesSettings["0"];

            Location = AddProperty(new SelectedModel<ILocationDescription>("l", this, locations));
            ProceduralLocation = AddProperty(new SelectedModel<IProceduralLocationDescription>("pl", this, proceduralLocations));
            Random = AddProperty(new Random("random", this, randomDescription));
            Tags = AddProperty(new BattleCharacters("tags", this, tagDescription));
            ProceduralSeed = AddProperty(new Long("procedural_seed", this));
            ProceduralEntitiesIndex = AddProperty(new Long("procedural_entities_index", this));
            Popularity = AddProperty(new Long("popularity", this));
            PopularityClanBoostTs = AddProperty(new Long("popularity_clan_boost_ts", this));
            BoostVisitorsCount = AddProperty(new Int("boost_visitors_count", this));
            BuilderGrade = AddProperty(new Int("builder_grade", this));
            BuilderRooms = AddProperty(new BuilderRooms("builder_rooms", this, builderRooms, allKeysStrategy));
            BuilderLimits = AddProperty(new LazyModels<IFurnitureDescription, IBuilderLimit>("builder_limits", this, furniture, allKeysStrategy));
            ApartmentLikes = AddProperty(new Int("apartment_likes", this));
            PlayersIndexes = AddProperty(new StringDualDictionary("players_indexes", this));
            Stalls = AddProperty(new Stalls("stalls", this, stallDescription));
            Bikes = AddProperty(new Bikes("bikes", this, bikesSettingsDescription));
            PvpKills = AddProperty(new PvpKills("pvp_kills", this));
            PvpSpawnPointIndexes = AddProperty(new PvpSpawnPointIndexes("pvp_spawn_points_indexes", this));
        }
    }
}
