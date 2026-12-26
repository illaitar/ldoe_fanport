// PORTED_CLASS: Assets.Core.Models.Users.Migrations.AddMetadataToTransactions
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class AddMetadataToTransactions : Migration
    {
        // PORTED_RVA: 0x5fb93ac
        public AddMetadataToTransactions(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
        }

        // PORTED_RVA: 0x5fb93b4
        public override void Migrate(IDictionary<string, object> node)
        {
            IDictionary<string, object> transactionsNode = node.GetOrCreateNode("transactions");
            Dictionary<string, object> newTransactions = new Dictionary<string, object>(transactionsNode.Count);
            foreach (string key in transactionsNode.Keys)
            {
                Dictionary<string, long> oldMap = transactionsNode.GetDictionaryStringLong(key);
                Dictionary<string, object> newMap = new Dictionary<string, object>(oldMap.Count);
                foreach (KeyValuePair<string, long> kvp in oldMap)
                {
                    Dictionary<string, object> entry = new Dictionary<string, object>();
                    entry.Add("timestamp", kvp.Value);
                    newMap.Add(kvp.Key, entry);
                }
                newTransactions.Add(key, newMap);
            }
            node["transactions"] = newTransactions;
        }
    }
}
