// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RemoveKeyMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class RemoveKeyMigration : Migration
    {
        private static readonly MigrationPathVisitor _removeLeafKey = RemoveLeafKey;
        private readonly MigrationPathSegment[] _path;

        // PORTED_RVA: 0x601eba4
        public RemoveKeyMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _path = MigrationPathParser.ParsePath(node.GetString("path", ""));
        }

        // PORTED_RVA: 0x601ec54
        public override void Migrate(IDictionary<string, object> node)
        {
            MigrationPathWalker.Walk(node, _path, _removeLeafKey);
        }

        // PORTED_RVA: 0x601ecd0
        private static bool RemoveLeafKey(IDictionary<string, object> parent, string leafKey)
        {
            parent.Remove(leafKey);
            return false;
        }
    }
}
