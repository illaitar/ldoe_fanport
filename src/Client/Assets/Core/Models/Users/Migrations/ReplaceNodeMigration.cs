// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ReplaceNodeMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public sealed class ReplaceNodeMigration : Migration
    {
        private readonly string _pathFrom;
        private readonly string _pathTo;
        private readonly bool _childrenOnly;

        // PORTED_RVA: 0x6028838
        public ReplaceNodeMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _pathFrom = node.GetString("path_from", "");
            _pathTo = node.GetString("path_to", "");
            _childrenOnly = node.GetBool("children_only", false);
        }

        // PORTED_RVA: 0x602894c
        public override void Migrate(IDictionary<string, object> node)
        {
            object movingValue = null;
            string leafKey = string.Empty;
            var fromParts = _pathFrom.Split('/');
            var currentFrom = node;
            for (int i = 0; i < fromParts.Length; i++)
            {
                var part = fromParts[i];
                if (i == fromParts.Length - 1)
                {
                    if (currentFrom.TryGetValue(part, out movingValue))
                    {
                        currentFrom.Remove(part);
                        leafKey = part;
                    }
                }
                else
                {
                    if (!currentFrom.ContainsKey(part))
                    {
                        return;
                    }

                    currentFrom = currentFrom.GetNode(part);
                }
            }

            if (movingValue == null)
            {
                return;
            }

            var toParts = _pathTo.Split('/');
            var currentTo = node;
            for (int i = 0; i < toParts.Length; i++)
            {
                var part = toParts[i];
                IDictionary<string, object> nextNode;
                if (!currentTo.ContainsKey(part))
                {
                    nextNode = currentTo.GetOrCreateNode(part);
                    currentTo[part] = nextNode;
                }
                else
                {
                    nextNode = currentTo.GetNode(part);
                }

                if (i == toParts.Length - 1)
                {
                    if (!_childrenOnly)
                    {
                        nextNode[leafKey] = movingValue;
                    }
                    else
                    {
                        var children = (IDictionary<string, object>)movingValue;
                        foreach (var childKey in children.Keys)
                        {
                            nextNode[childKey] = children[childKey];
                        }
                    }
                }

                currentTo = nextNode;
            }
        }
    }
}
