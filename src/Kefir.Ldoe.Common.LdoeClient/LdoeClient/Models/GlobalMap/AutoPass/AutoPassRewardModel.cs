// PORTED_CLASS: LdoeClient.Models.GlobalMap.AutoPass.AutoPassRewardModel
using System;
using System.Collections.Generic;
using System.Linq;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using LdoeClient.Models.Fields.GlobalMapFields;
using Models.Entities;
using Models.Model.Autopass.AutopassRewards;
using Models.Model.InventoryItem;

namespace LdoeClient.Models.GlobalMap.AutoPass
{
    public class AutoPassRewardModel : IAutoPassRewardModel, IListener
    {
        private readonly IAutopassRewards _autopassRewards;
        private readonly Framework.Legacy.Core.Collection.IReadOnlyCollection<IInventoryItemDescription> _itemDescriptions;
        private List<IAutoPassItemRewardModel> _itemRewards;
        private readonly IField<long> _tsField;

        // PORTED_RVA: 0x899f050
        // PORTED_RVA: 0x899f0ec
        public event Action RewardsUpdated;

        // PORTED_RVA: 0x899f898
        public bool HasRewards => _autopassRewards.HasRewards;

        // PORTED_RVA: 0x899fd64
        public long Silver => _autopassRewards.Silver;

        // PORTED_RVA: 0x899fe10
        public IEnumerable<IAutoPassItemRewardModel> Items => _itemRewards;

        // PORTED_RVA: 0x899fe18
        // PORTED_RVA: 0x899ffd4
        // PORTED_RVA: 0x89a003c
        // PORTED_RVA: 0x89a0044
        // PORTED_RVA: 0x89a00f0
        public IEnumerable<string> IgnoredItems => _itemRewards.Where(x => !x.Selected).Select(x => x.Item.Id);

        // PORTED_RVA: 0x899f188
        public AutoPassRewardModel(
            IUpdater<IUserEntity> userUpdater,
            Framework.Legacy.Core.Collection.IReadOnlyCollection<IInventoryItemDescription> itemDescriptions)
        {
            _autopassRewards = userUpdater.Entity.AutopassRewards;
            _itemDescriptions = itemDescriptions;
            _tsField = new AutoPassTsField(userUpdater);
        }

        // PORTED_RVA: 0x899f318
        private void OnRewardsUpdated(string entityId, long oldValue, long newValue)
        {
            if (!HasRewards)
            {
                return;
            }
            var rewards = new List<IAutoPassItemRewardModel>();
            foreach (var itemId in _autopassRewards.Items)
            {
                int count = _autopassRewards.GetCount(itemId);
                var item = _itemDescriptions[itemId];
                rewards.Add(new AutoPassItemRewardModel(count, item));
            }
            _itemRewards = rewards;
            RewardsUpdated?.Invoke();
        }

        // PORTED_RVA: 0x899f93c
        public void AddListener()
        {
            _tsField.AddListener();
            _tsField.ValueChanged += OnRewardsUpdated;
        }

        // PORTED_RVA: 0x899faa0
        public void RemoveListener()
        {
            _tsField.RemoveListener();
            _tsField.ValueChanged -= OnRewardsUpdated;
        }

        // PORTED_RVA: 0x899fc0c
        public bool HasQuickTournamentPoints(string id)
        {
            return _autopassRewards.HasQuickTournamentPoints(id);
        }

        // PORTED_RVA: 0x899fcb8
        public int GetQuickTournamentPoints(string id)
        {
            return _autopassRewards.GetQuickTournamentPoints(id);
        }
    }
}
