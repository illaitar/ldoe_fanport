// PORTED_CLASS: Assets.Core.Models.Users.Migrations.SetPathValueWithFiltersMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public sealed class SetPathValueWithFiltersMigration : Migration
    {
        private readonly MigrationPathSegment[] _path;
        private readonly object _value;
        private readonly MigrationPathVisitor _setLeafValue;

        // PORTED_RVA: 0x6031a94
        public SetPathValueWithFiltersMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _path = MigrationPathParser.ParsePath(node.GetString("path", ""));
            _value = node["value"];
            _setLeafValue = SetLeafValue;
        }

        // PORTED_RVA: 0x6031c30
        public override void Migrate(IDictionary<string, object> node)
        {
            MigrationPathWalker.Walk(node, _path, _setLeafValue, true);
        }

        // PORTED_RVA: 0x6031c4c
        private bool SetLeafValue(IDictionary<string, object> parent, string leafKey)
        {
            parent[leafKey] = _value;
            return false;
        }
    }
}
