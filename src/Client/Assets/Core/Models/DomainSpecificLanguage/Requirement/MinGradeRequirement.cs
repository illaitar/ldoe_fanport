// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.MinGradeRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Rooms;
using Assets.Core.Models.Entity;
using Extensions;
using Framework.Legacy.Core.Either;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class MinGradeRequirement : RoomRequirement
    {
        private readonly int _minGrade;

        // PORTED_RVA: 0x476a918
        public MinGradeRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _minGrade = descrNode.GetInt("min_grade", 0);
        }

        // PORTED_RVA: 0x476a9ec
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            IEither<bool, IRoom> roomResult = FindRoom(entity, arguments);
            if (!roomResult.IsRight)
            {
                return false;
            }
            return roomResult.AsRight.GetRoomInfo().Item2 >= _minGrade;
        }
    }
}
