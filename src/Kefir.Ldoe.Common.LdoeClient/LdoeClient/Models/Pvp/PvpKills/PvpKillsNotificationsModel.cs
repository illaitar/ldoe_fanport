// PORTED_CLASS: LdoeClient.Models.Pvp.PvpKills.PvpKillsNotificationsModel
using System;
using Framework.Legacy.Ecs.Collection;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using Models.Entities;
using Models.Model.PvpKills;

namespace LdoeClient.Models.Pvp.PvpKills
{
    public class PvpKillsNotificationsModel : IPvpKillsNotificationsModel, IListener
    {
        private readonly IPvpKills _pvpKills;
        private readonly IUpdater<IBattleWorldEntity> _worldEntityUpdater;
        private long _lastServerUpdateTs;

        // PORTED_RVA: 0x897e260
        // PORTED_RVA: 0x897e310
        public event Action<int, int> PvpKillAdded;

        // PORTED_RVA: 0x897e3c0
        public PvpKillsNotificationsModel(IPvpKills pvpKills, IUpdater<IBattleWorldEntity> worldEntityUpdater)
        {
            _pvpKills = pvpKills;
            _worldEntityUpdater = worldEntityUpdater;
        }

        // PORTED_RVA: 0x897e404
        private void OnPvpKill(ICollectionModel<IPvpKill> model, IPvpKill item)
        {
            if (Convert.ToInt64(item.Id) >= _lastServerUpdateTs)
            {
                PvpKillAdded?.Invoke(item.Killer, item.Victim);
            }
        }

        // PORTED_RVA: 0x897e5e0
        private void OnWorldEntityUpdated(long ts)
        {
            _lastServerUpdateTs = ts;
        }

        // PORTED_RVA: 0x897e5e8
        public void AddListener()
        {
            _worldEntityUpdater.Updated += OnWorldEntityUpdated;
            _pvpKills.Added += OnPvpKill;
        }

        // PORTED_RVA: 0x897e794
        public void RemoveListener()
        {
            _worldEntityUpdater.Updated -= OnWorldEntityUpdated;
            _pvpKills.Added -= OnPvpKill;
        }
    }
}
