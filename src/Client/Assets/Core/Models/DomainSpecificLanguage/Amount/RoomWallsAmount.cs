// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.RoomWallsAmount
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Rooms;
using Assets.Core.Models.Entity;
using Extensions;
using Framework.Legacy.Core.Either;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class RoomWallsAmount : RoomAmount
    {
        private readonly List<string> _gradeIds;

        // PORTED_RVA: 0x47e5d84
        public RoomWallsAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _gradeIds = descrNode.GetStringList("grade_ids");
        }

        // PORTED_RVA: 0x47e5dfc
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            IEither<bool, IRoom> room = FindRoom(entity, arguments);
            if (room.IsLeft)
            {
                return 0.0;
            }

            return _gradeIds.Count == 0
                ? room.AsRight.Walls.Count
                : room.AsRight.Walls.Count(walls => _gradeIds.Contains(walls.CurrentGradeDescription.Id));
        }
    }
}
