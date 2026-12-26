// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ExperienceMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class ExperienceMigration : Migration
    {
        private readonly List<IList<object>> _table;

        // PORTED_RVA: 0x5fe5414
        public ExperienceMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _table = new List<IList<object>>();
            foreach (var row in node.GetObjectList("table"))
            {
                _table.Add((IList<object>)row);
            }
        }

        // PORTED_RVA: 0x5fe5808
        public override void Migrate(IDictionary<string, object> node)
        {
            var expNode = node.GetNode("player").GetOrCreateNode("resources").GetOrCreateNode("experience");
            double exp = expNode.GetDouble("experience", 0d);
            int index = -1;
            foreach (var row in _table)
            {
                if ((double)row[0].NormalizeToPrimitiveValue() <= exp)
                {
                    index++;
                }
            }
            if (index >= 0)
            {
                expNode["experience"] = exp + (double)_table[index][1].NormalizeToPrimitiveValue();
            }
        }
    }
}
