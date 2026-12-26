// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.PositionRequirement
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class PositionRequirement : Requirement
    {
        private readonly List<List<int>> _validPositions;

        // PORTED_RVA: 0x4771ef4
        public PositionRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            IList<object> positionsList = descrNode.GetObjectList("valid_positions");
            _validPositions = new List<List<int>>(positionsList.Count);
            for (int i = 0; i < positionsList.Count; i++)
            {
                List<int> intList = positionsList.GetIntList(i);
                _validPositions.Add(new List<int> { intList[0], intList[1] });
            }
        }

        // PORTED_RVA: 0x47722a0
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (arguments == null)
            {
                return false;
            }
            int x = (int)arguments.GetLong("x", 0L);
            int y = (int)arguments.GetLong("y", 0L);
            return _validPositions.Any(position => position[0] == x && position[1] == y);
        }
    }
}
