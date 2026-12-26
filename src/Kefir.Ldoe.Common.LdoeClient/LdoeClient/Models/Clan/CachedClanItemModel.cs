// PORTED_CLASS: LdoeClient.Models.Clan.CachedClanItemModel
using System.Collections;
using System.Collections.Generic;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.String;
using Models.Model.ClanJoin;
using Models.Model.ClanMember;
using Models.Model.ClanMembers;

namespace LdoeClient.Models.Clan
{
    public class CachedClanItemModel : ICachedClanItemModel, IEnumerable<IClanMember>, IEnumerable
    {
        // PORTED_RVA: 0x89c8dac
        public long ExpireTs { get; }

        // PORTED_RVA: 0x89c8db4
        public IClanMember Leader { get; }

        // PORTED_RVA: 0x89c8dbc
        public string ClanName { get; }

        // PORTED_RVA: 0x89c8dc4
        public string ClanDescription { get; }

        // PORTED_RVA: 0x89c8dcc
        public int Count { get; }

        // PORTED_RVA: 0x89c8dd4
        public int MaxMembers { get; }

        // PORTED_RVA: 0x89c8ddc
        public bool IsFulled { get; }

        // PORTED_RVA: 0x89c8de4
        public IClanJoinType JoinType { get; }

        // PORTED_RVA: 0x89c8dec
        private IClanMembers ClanMembers { get; }

        // PORTED_RVA: 0x89c81b4
        public CachedClanItemModel(IEntity entity, long expireTs, IBadWordsModel badWordsModel)
        {
            ClanMembers = entity.Get<IClanMembers>("members");
            ClanName = entity.Get<IModels<IString>>("strings")["name"].Value;
            ClanDescription = badWordsModel.Filter(entity.Get<IModels<IString>>("strings")["description"].Value);
            Count = ClanMembers.Count;
            MaxMembers = (int)ClanMembers.Description.Limit;
            IsFulled = Count == MaxMembers;
            JoinType = entity.Get<IClanJoinType>("join_type");
            ExpireTs = expireTs;
            foreach (var member in this)
            {
                if (member.Rank.Id == ClanMembers.Description.LeaderRank.Id)
                {
                    Leader = member;
                    break;
                }
            }
        }

        // PORTED_RVA: 0x89c8d80
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x89c8d14
        public IEnumerator<IClanMember> GetEnumerator()
        {
            foreach (var key in ClanMembers.Keys)
            {
                yield return ClanMembers[key];
            }
        }
    }
}
