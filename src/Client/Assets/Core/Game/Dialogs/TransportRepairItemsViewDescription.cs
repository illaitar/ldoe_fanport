// PORTED_CLASS: Assets.Core.Game.Dialogs.TransportRepairItemsViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs
{
    public class TransportRepairItemsViewDescription
    {
        public readonly List<TransportRepairItemsRowViewDescription> RepairStacks;
        private Dictionary<string, int> _repairAmounts;
        private List<string> _itemsList;

        public string RewardId { get; private set; }

        // PORTED_RVA: 0x4d3d130
        public List<string> ItemsList => _itemsList;

        // PORTED_RVA: 0x4d3c930
        public TransportRepairItemsViewDescription(IDictionary<string, object> descrNode)
        {
            RewardId = descrNode.GetString("reward_id", string.Empty);
            _repairAmounts = new Descriptions<int>();
            _itemsList = new List<string>();
            RepairStacks = new List<TransportRepairItemsRowViewDescription>();

            foreach (IDictionary<string, object> node in descrNode.GetNodeList("repair_stacks"))
            {
                TransportRepairItemsRowViewDescription row = new TransportRepairItemsRowViewDescription(node);
                foreach (int key in row.Stacks.Keys)
                {
                    foreach (string item in row.Stacks[key])
                    {
                        _itemsList.Add(item);
                        _repairAmounts.Add(item, key);
                    }
                }

                RepairStacks.Add(row);
            }
        }

        // PORTED_RVA: 0x4d3d138
        public int GetRepairReward(string stackId)
        {
            return _repairAmounts[stackId];
        }
    }
}
