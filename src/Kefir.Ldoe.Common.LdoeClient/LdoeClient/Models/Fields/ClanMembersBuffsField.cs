// PORTED_CLASS: LdoeClient.Models.Fields.ClanMembersBuffsField
using System.Collections.Generic;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using Models.Model.ClanMemberBuffs;
using Models.Model.ClanMembersBuffs;

namespace LdoeClient.Models.Fields
{
    public class ClanMembersBuffsField
    {
        private readonly IUpdater<IEntity> _updater;
        private readonly IClanMembersBuffs _clanMembersBuffs;
        private List<IClanMemberBuffs> _added = new List<IClanMemberBuffs>();
        private List<IClanMemberBuffs> _removed = new List<IClanMemberBuffs>();

        // PORTED_RVA: 0x89aaa48
        // PORTED_RVA: 0x89aaae4
        public event ClanMemberBuffsHandler Added;

        // PORTED_RVA: 0x89aab80
        // PORTED_RVA: 0x89aac1c
        public event ClanMemberBuffsHandler Removed;

        // PORTED_RVA: 0x89ab700
        public IClanMembersBuffs Value => _clanMembersBuffs;

        // PORTED_RVA: 0x89aacb8
        public ClanMembersBuffsField(IUpdater<IEntity> updater)
        {
            _updater = updater;
            _clanMembersBuffs = updater.Entity.Get<IClanMembersBuffs>("members_buffs");
        }

        // PORTED_RVA: 0x89aaea8
        private void OnAdded(ICollectionModel<IClanMemberBuffs> model, IClanMemberBuffs item)
        {
            _added.Add(item);
        }

        // PORTED_RVA: 0x89aaf54
        private void OnRemoved(ICollectionModel<IClanMemberBuffs> model, IClanMemberBuffs item)
        {
            _removed.Add(item);
        }

        // PORTED_RVA: 0x89ab000
        private void OnUpdated(long ts)
        {
            foreach (var item in _removed)
            {
                Removed?.Invoke(item);
            }
            _removed.Clear();
            foreach (var item in _added)
            {
                Added?.Invoke(item);
            }
            _added.Clear();
        }

        // PORTED_RVA: 0x89ab260
        public void AddListener()
        {
            _clanMembersBuffs.Added += OnAdded;
            _clanMembersBuffs.Removed += OnRemoved;
            _updater.Updated += OnUpdated;
        }

        // PORTED_RVA: 0x89ab4ac
        public void RemoveListener()
        {
            _clanMembersBuffs.Added -= OnAdded;
            _clanMembersBuffs.Removed -= OnRemoved;
            _updater.Updated -= OnUpdated;
        }
    }
}
