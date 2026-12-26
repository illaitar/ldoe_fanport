// PORTED_CLASS: Assets.Core.Models.Users.Migrations.MigrationReferences.InboxMigrationData
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations.MigrationReferences
{
    public class InboxMigrationData : BaseMigrationData
    {
        private readonly IDictionary<string, object> _groups;
        private readonly IDictionary<string, object> _items;

        // PORTED_RVA: 0x604a9cc
        public InboxMigrationData(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            _groups = descrNode.GetNode("groups");
            _items = descrNode.GetNode("items");
        }

        // PORTED_RVA: 0x604aa88
        public int GetStackMaxAmount(string itemId)
        {
            IDictionary<string, object> itemNode = _items.TryGetNode(itemId);
            if (itemNode == EmptyRaw.Default)
            {
                throw new Exception(string.Format("Item '{0}' with items Id '{1}' was not found in '{2}' migration data", itemNode, itemId, Id));
            }
            string groupId = itemNode.GetString("group", "");
            IDictionary<string, object> groupNode = _groups.TryGetNode(groupId);
            if (groupNode == EmptyRaw.Default)
            {
                throw new Exception("Group '" + groupId + "' was not found in '" + Id + "' migration data");
            }
            return groupNode.GetInt("max_amount", 1);
        }
    }
}
