// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.RoomAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Rooms;
using Assets.Core.Models.Entity;
using Framework.Legacy.Core.Either;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public abstract class RoomAmount : Amount
    {
        // PORTED_RVA: 0x47e4f24
        protected RoomAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47e4f2c
        protected IEither<bool, IRoom> FindRoom(IEntity entity, IArguments arguments)
        {
            if (arguments == null)
            {
                return new Left<bool, IRoom>(false);
            }

            if (arguments.ContainsKey("room"))
            {
                return new Right<bool, IRoom>((IRoom)arguments.GetObject("room"));
            }

            int x = (int)arguments.GetLong("x", 0L);
            int y = (int)arguments.GetLong("y", 0L);
            IRoom room = entity.Context.Location.RoomsModel.GetRoom(x, y);
            return room == null ? (IEither<bool, IRoom>)new Left<bool, IRoom>(false) : new Right<bool, IRoom>(room);
        }
    }
}
