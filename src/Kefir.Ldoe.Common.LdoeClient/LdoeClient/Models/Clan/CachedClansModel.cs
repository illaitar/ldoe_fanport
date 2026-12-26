// PORTED_CLASS: LdoeClient.Models.Clan.CachedClansModel
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Models.Entities;
using Models.Model.Ratings.Description;

namespace LdoeClient.Models.Clan
{
    public class CachedClansModel
    {
        public const long LiveTime = 300000L;

        private readonly INow _now;
        private readonly IEntityContext _entityContext;
        private readonly IBadWordsModel _badWordsModel;
        private readonly IDictionary<string, LinkedListNode<ICachedClanItemModel>> _clans;
        private readonly LinkedList<ICachedClanItemModel> _list;
        private IDisposable _timer;

        // PORTED_RVA: 0x89c92ac
        public CachedClansModel(INow now, IEntityContext entityContext, IBadWordsModel badWordsModel)
        {
            _clans = new Dictionary<string, LinkedListNode<ICachedClanItemModel>>();
            _list = new LinkedList<ICachedClanItemModel>();
            _now = now;
            _entityContext = entityContext;
            _badWordsModel = badWordsModel;
        }

        // PORTED_RVA: 0x89c93cc
        public void UpdateClan(string name, IValue value)
        {
            if (_clans.TryGetValue(name.ToLower(), out var node))
            {
                var clan = node.Value;
                _list.Remove(node);
                _clans.Remove(clan.ClanName);
            }
            AddClan(value);
        }

        // PORTED_RVA: 0x89c95d8
        private void AddClan(IValue fromValue)
        {
            var description = _entityContext.References.Get<IEntityDescription>("entities")["clan"];
            var entity = CreateClanEntity(description, _entityContext);
            entity.From(fromValue);
            var clan = CreateClanItemModel(entity, (long)_now.Get + LiveTime, _badWordsModel);
            if (_list.Count == 0)
            {
                _timer = _entityContext.Timers.StartTimer(clan.ExpireTs, OnTimerElapsed);
            }
            var node = _list.AddLast(clan);
            _clans.Add(clan.ClanName.ToLower(), node);
        }

        // PORTED_RVA: 0x89c9c08
        private void OnTimerElapsed()
        {
            _timer = null;
            _clans.Remove(_list.First.Value.ClanName.ToLower());
            _list.RemoveFirst();
            if (_list.Count > 0)
            {
                _timer = _entityContext.Timers.StartTimer(_list.First.Value.ExpireTs, OnTimerElapsed);
            }
        }

        // PORTED_RVA: 0x89c9f98
        public bool TryGetClanByName(string name, out ICachedClanItemModel clan)
        {
            if (_clans.TryGetValue(name.ToLower(), out var node))
            {
                clan = node.Value;
                return true;
            }
            clan = null;
            return false;
        }

        // PORTED_RVA: 0x89ca0a8
        public void RemoveListeners()
        {
            if (_timer != null)
            {
                _timer.Dispose();
                _timer = null;
            }
        }

        // PORTED_RVA: 0x89ca160
        protected virtual IEntity CreateClanEntity(IEntityDescription clanEntityDescription, IEntityContext entityContext)
        {
            var tournamentKeys = entityContext.References.Get<ClientTournamentRule>("tournaments_client").Keys;
            return new ClanEntity("clan_entity", clanEntityDescription, entityContext, tournamentKeys);
        }

        // PORTED_RVA: 0x89ca388
        protected virtual ICachedClanItemModel CreateClanItemModel(IEntity entity, long expireTs, IBadWordsModel badWordsModel)
        {
            return new CachedClanItemModel(entity, expireTs, badWordsModel);
        }
    }
}
