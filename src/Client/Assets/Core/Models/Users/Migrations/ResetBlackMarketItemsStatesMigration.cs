// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ResetBlackMarketItemsStatesMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class ResetBlackMarketItemsStatesMigration : Migration
    {
        private readonly string _blackMarketId;
        private readonly Dictionary<string, HashSet<int>> _poolExceptions = new Dictionary<string, HashSet<int>>();

        // PORTED_RVA: 0x602dbf4
        public ResetBlackMarketItemsStatesMigration(IDictionary<string, object> descrNode, MigrationContext context)
            : base(descrNode, context)
        {
            _blackMarketId = descrNode.GetString("black_market_id", "");
            var exceptionsNode = descrNode.GetNode("pool_exceptions");
            foreach (var poolKey in exceptionsNode.Keys)
            {
                _poolExceptions[poolKey] = exceptionsNode.GetHashSet<int>(poolKey);
            }
        }

        // PORTED_RVA: 0x602e04c
        public override void Migrate(IDictionary<string, object> node)
        {
            var blackMarketNode = node
                .TryGetNode("player")
                .TryGetNode("player_storages")
                .TryGetNode("market_dialog")
                .TryGetNode(_blackMarketId);

            if (blackMarketNode == EmptyRaw.Default)
            {
                return;
            }

            var poolsNode = blackMarketNode.GetOrCreateNode("pools");
            var emptySet = new HashSet<int>(0);

            foreach (var poolKey in poolsNode.Keys)
            {
                var exceptions = _poolExceptions.GetValueOrDefault(poolKey, emptySet);
                var poolNode = poolsNode.GetOrCreateNode(poolKey);
                var items = poolNode.GetIntList("items");
                var states = poolNode.GetIntList("states");
                poolNode["states"] = MigrateStates(items, states, exceptions);
            }

            blackMarketNode["pools"] = poolsNode;
        }

        // PORTED_RVA: 0x602e68c
        private List<int> MigrateStates(List<int> items, List<int> states, HashSet<int> indexExceptions)
        {
            var result = new List<int>(states.Count);
            for (int i = 0; i < states.Count && i < items.Count; i++)
            {
                result.Add(indexExceptions.Contains(items[i]) ? states[i] : GetMigratedState(states[i]));
            }

            return result;
        }

        // PORTED_RVA: 0x602e83c
        private int GetMigratedState(int state)
        {
            return state != 0 ? 1 : 0;
        }
    }
}
