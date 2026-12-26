// PORTED_CLASS: Models.Entities.ClanEntity
using System.Collections.Generic;
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Ecs.Strategy;
using Framework.Legacy.Ecs.String;
using Models.Collection;
using Models.Model.BoolModel;
using Models.Model.Buffs;
using Models.Model.ClanChat;
using Models.Model.ClanJoin;
using Models.Model.ClanLanguage;
using Models.Model.ClanMembers;
using Models.Model.ClanMembersBuffs;
using Models.Model.ClanRename;
using Models.Model.ClanRequests;
using Models.Model.History;
using Models.Model.HubPlayersBattleData;
using Models.Model.Long;
using Models.Model.MapPoint;
using Models.Model.Ratings;
using Models.Model.StringDualDictionary;
using Models.Model.StringSetModel;

namespace Models.Entities
{
    public class ClanEntity : Entity<IEntityDescription>, IClanEntity, IEntity, IDescribedModel<IEntityDescription>, IModel, IProperty, IIdentified, IDescribed<IEntityDescription>
    {
        private readonly IStringDualDictionary MembersIndexes;
        private readonly ILong MembersLastIndex;
        private readonly IClanLanguage Language;
        private readonly IHistory History;
        private readonly IBoolModel Deleted;
        private readonly IClanRename ClanRename;
        private readonly ILong MigrationVersion;
        private readonly IBuffs Buffs;
        private readonly ILong BuffsVersion;
        private readonly IClanMembersBuffs MembersBuffs;
        private readonly IHubPlayersBattleData PlayersBattleData;
        private readonly IStringSetModel Leaving;

        // PORTED_RVA: 0x8c22724
        public IModels<IString> Strings { get; }

        // PORTED_RVA: 0x8c2272c
        public IClanMembers ClanMembers { get; }

        // PORTED_RVA: 0x8c22734
        public IClanJoinType JoinType { get; }

        // PORTED_RVA: 0x8c2273c
        public IClanRequests Requests { get; }

        // PORTED_RVA: 0x8c22744
        public IClanChat Chat { get; }

        // PORTED_RVA: 0x8c2274c
        public IModels<IMapPoint> MapPoints { get; }

        // PORTED_RVA: 0x8c22754
        public TournamentMemberCollection TournamentsCollection { get; }

        // PORTED_RVA: 0x8c212cc
        public ClanEntity(string id, IEntityDescription description, IEntityContext context, IEnumerable<string> tournamentsId)
            : base(id, description, context)
        {
            var allKeysStrategy = new AllKeysStrategy();
            var references = context.References;
            var mapPoints = references.Get<IMapPointDescription>("map_points");
            var strings = references.Get<IStringDescription>("strings");
            var clanMembers = references.Get<IClanMembersDescription>("clan_members");
            var clanRequests = references.Get<IClanRequestsDescription>("clan_requests");

            var clanMembersDescription = clanMembers["0"];
            var clanRequestsDescription = clanRequests["0"];

            var stringsProxy = new ProxyCollection<IStringDescription>(strings, new List<string>
            {
                "name",
                "description",
                "day_message"
            });
            var stringsStrategies = new Dictionary<string, IStrategy>
            {
                { "database", new KeysStrategy(new List<string> { "name", "description", "day_message" }) },
                { "member", new KeysStrategy(new List<string> { "name", "description", "day_message" }) },
                { "public", new KeysStrategy(new List<string> { "name", "description" }) }
            };
            var stringsStrategy = new DefinitionStrategy(new SimpleDictionaryCollection<IStrategy>(stringsStrategies));

            Strings = AddProperty(new LazyModels<IStringDescription, IString>("strings", this, stringsProxy, stringsStrategy));
            ClanMembers = AddProperty(new ClanMembers("members", this, clanMembersDescription));
            MembersIndexes = AddProperty(new StringDualDictionary("members_indexes", this));
            MembersLastIndex = AddProperty(new Long("members_last_index", this));
            Language = AddProperty(new ClanLanguage("language", this));
            JoinType = AddProperty(new ClanJoinType("join_type", this));
            Requests = AddProperty(new ClanRequests("requests", this, clanRequestsDescription));
            Chat = AddProperty(new ClanChat("chat", this));
            History = AddProperty(new History("history", this));
            Deleted = AddProperty(new BoolModel("deleted", this));
            ClanRename = AddProperty(new ClanRename("clan_rename", this));
            MigrationVersion = AddProperty(new Long("migration_version", this));
            Buffs = AddProperty(new Buffs("buffs", this));
            BuffsVersion = AddProperty(new Long("buffs_version", this));
            MembersBuffs = AddProperty(new ClanMembersBuffs("members_buffs", this));
            MapPoints = AddProperty(new LazyModels<IMapPointDescription, IMapPoint>("map_points", this, mapPoints, allKeysStrategy));
            PlayersBattleData = AddProperty(new HubPlayersBattleData("players_battle_data", this));
            Leaving = AddProperty(new StringSetModel("leaving", this));
            TournamentsCollection = AddProperty(new TournamentMemberCollection("tournaments", this, tournamentsId));
        }
    }
}
