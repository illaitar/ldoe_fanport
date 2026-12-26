// PORTED_CLASS: Assets.Core.Models.Users.Migrations.DogBoxConvertingItemRules
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class DogBoxConvertingItemRules
    {
        private readonly string _replaceStackId;

        // PORTED_RVA: 0x5fd7e0c
        public DogBoxConvertingItemRules(IDictionary<string, object> node)
        {
            _replaceStackId = node.GetString("replace_stack_id", "");
        }

        // PORTED_RVA: 0x5fd7e98
        public bool Check(IDictionary<string, object> cellNode)
        {
            string color = cellNode.TryGetNode("stack").GetString("color", "");
            return string.IsNullOrEmpty(color);
        }

        // PORTED_RVA: 0x5fd7f2c
        public void Migrate(IDictionary<string, object> cellNode)
        {
            cellNode["stack_id"] = _replaceStackId;
        }
    }
}
