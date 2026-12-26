// PORTED_CLASS: Assets.Core.Models.Users.Migrations.EquipStackMigrationInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    internal sealed class EquipStackMigrationInfo
    {
        public enum OperationType
        {
            Remove = 0,
            Add = 1,
        }

        private string _operation;

        public string Stack { get; private set; }

        public OperationType Operation
        {
            // PORTED_RVA: 0x601b358
            get
            {
                if (_operation == "remove")
                {
                    return OperationType.Remove;
                }
                if (_operation == "add")
                {
                    return OperationType.Add;
                }
                throw new ArgumentOutOfRangeException();
            }
        }

        public IDictionary<string, double> StatAdditions { get; private set; }

        public IDictionary<string, double> StatMultipliers { get; private set; }

        // PORTED_RVA: 0x6019db8
        public EquipStackMigrationInfo(IDictionary<string, object> node)
        {
            Stack = node.GetString("stack", "");
            _operation = node.GetString("operation", "remove");
            StatAdditions = new Dictionary<string, double>();
            var statAdditions = node.TryGetNode("stat_additions");
            foreach (var kvp in statAdditions)
            {
                StatAdditions[kvp.Key] = statAdditions.GetDouble(kvp.Key, 0d);
            }
            StatMultipliers = new Dictionary<string, double>();
            var statMultipliers = node.TryGetNode("stat_multipliers");
            foreach (var kvp in statMultipliers)
            {
                StatMultipliers[kvp.Key] = statMultipliers.GetDouble(kvp.Key, 0d);
            }
        }
    }
}
