// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.RoomFoundationAmount
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Rooms;
using Assets.Core.Models.Entity;
using Extensions;
using Framework.Legacy.Core.Either;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class RoomFoundationAmount : RoomAmount
    {
        private readonly List<string> _gradeIds;

        // PORTED_RVA: 0x47e5348
        public RoomFoundationAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _gradeIds = descrNode.GetStringList("grade_ids");
        }

        // PORTED_RVA: 0x47e53c0
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            IEither<bool, IRoom> room = FindRoom(entity, arguments);
            if (room.IsLeft)
            {
                return 0.0;
            }

            return _gradeIds.Count == 0
                ? room.AsRight.Foundations.Count
                : room.AsRight.Foundations.Count(foundation => _gradeIds.Contains(foundation.CurrentGradeDescription.Id));
        }
    }
}
