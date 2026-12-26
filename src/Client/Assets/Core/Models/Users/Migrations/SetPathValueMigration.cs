// PORTED_CLASS: Assets.Core.Models.Users.Migrations.SetPathValueMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class SetPathValueMigration : Migration
    {
        private readonly MigrationPathSegment[] _path;
        private readonly object _value;
        private readonly MigrationPathVisitor _setLeafValue;

        // PORTED_RVA: 0x6031818
        public SetPathValueMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _path = MigrationPathParser.ParsePath(node.GetString("path", ""));
            _value = node["value"];
            _setLeafValue = SetLeafValue;
        }

        // PORTED_RVA: 0x60319b4
        public override void Migrate(IDictionary<string, object> node)
        {
            MigrationPathWalker.Walk(node, _path, _setLeafValue, true);
        }

        // PORTED_RVA: 0x60319d0
        private bool SetLeafValue(IDictionary<string, object> parent, string leafKey)
        {
            parent[leafKey] = _value;
            return false;
        }
    }
}
