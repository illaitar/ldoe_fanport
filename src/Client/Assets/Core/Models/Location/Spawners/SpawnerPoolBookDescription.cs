// PORTED_CLASS: Assets.Core.Models.Location.Spawners.SpawnerPoolBookDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Location.Spawners
{
    public sealed class SpawnerPoolBookDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5d19ec8
        public bool IsEmpty { get; }
        // PORTED_RVA: 0x5d19ed0
        public IReadOnlyList<SpawnerPoolRowDescription> Rows { get; }
        // PORTED_RVA: 0x5d19ed8
        public IReadOnlyList<string> ParseIssues { get; }

        // PORTED_RVA: 0x5d19ee0
        public SpawnerPoolBookDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            SpawnerPoolDescription built = Build(id, descrNode);
            IsEmpty = built.IsEmpty;
            Rows = built.Rows;
            ParseIssues = built.ParseIssues;
        }

        // PORTED_RVA: 0x5d19f44
        private static SpawnerPoolDescription Build(string id, IDictionary<string, object> descrNode)
        {
            string type = descrNode.GetString("type", string.Empty);
            if (type == "empty")
            {
                return SpawnerPoolDescription.FromEmpty(SpawnerPoolDescription.BookOwner, id, descrNode);
            }
            SpawnerPoolDescription pool = SpawnerPoolDescription.FromAvatars(SpawnerPoolDescription.BookOwner, id, descrNode);
            if (string.IsNullOrEmpty(type) || type == "simple")
            {
                return pool;
            }
            return SpawnerPoolDescription.WithUnknownType(pool, SpawnerPoolDescription.BookOwner, id, type);
        }
    }
}
