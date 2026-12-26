// PORTED_CLASS: Assets.Core.Models.Location.BuilderPlaceDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Location
{
    public readonly struct BuilderPlaceDescription
    {
        private const int _quarterTurns = 4;

        // PORTED_RVA: 0x5ced05c
        public (int x, int z) Position { get; }

        // PORTED_RVA: 0x5ced064
        public int Rotation { get; }

        // PORTED_RVA: 0x5ced06c
        public BuilderPlaceDescription(IDictionary<string, object> descrNode)
            : this(descrNode, out _)
        {
        }

        // PORTED_RVA: 0x5ced084
        public BuilderPlaceDescription(IDictionary<string, object> descrNode, out int authoredRotation)
        {
            IList<int> intList = descrNode.GetIntList("position");
            authoredRotation = descrNode.GetInt("rotation", 0);
            Position = intList.Count < 2 ? (0, 0) : (intList[0], intList[1]);
            Rotation = Normalize(authoredRotation);
        }

        // PORTED_RVA: 0x5ced1e8
        private static int Normalize(int rotation)
        {
            int normalized = rotation % _quarterTurns;
            if (normalized < 0)
            {
                normalized += _quarterTurns;
            }
            return normalized;
        }
    }
}
