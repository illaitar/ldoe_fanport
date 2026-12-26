// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.RoomFurnitureAmount
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Rooms;
using Assets.Core.Models.Entity;
using Extensions;
using Framework.Legacy.Core.Either;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class RoomFurnitureAmount : RoomAmount
    {
        private readonly List<string> _furnitureIds;

        // PORTED_RVA: 0x47e5864
        public RoomFurnitureAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _furnitureIds = descrNode.GetStringList("furniture_ids");
        }

        // PORTED_RVA: 0x47e58dc
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            IEither<bool, IRoom> room = FindRoom(entity, arguments);
            if (room.IsLeft)
            {
                return 0.0;
            }

            return _furnitureIds.Count == 0
                ? room.AsRight.Furnitures.Count
                : room.AsRight.Furnitures.Count(furniture => _furnitureIds.Contains(furniture.Description.Id));
        }
    }
}
