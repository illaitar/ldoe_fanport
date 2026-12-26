// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RoomRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public abstract class RoomRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        // PORTED_RVA: 0x476a988
        protected RoomRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4776ce8
        protected virtual global::Framework.Legacy.Core.Either.IEither<bool, global::Assets.Core.Models.Builder.Rooms.IRoom> FindRoom(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments)
        {
            if (arguments == null || entity.Context.Location == null)
            {
                return new global::Framework.Legacy.Core.Either.Left<bool, global::Assets.Core.Models.Builder.Rooms.IRoom>(false);
            }

            if (arguments.ContainsKey("room"))
            {
                return new global::Framework.Legacy.Core.Either.Right<bool, global::Assets.Core.Models.Builder.Rooms.IRoom>((global::Assets.Core.Models.Builder.Rooms.IRoom)arguments.GetObject("room"));
            }

            int x = (int)arguments.GetLong("x");
            int y = (int)arguments.GetLong("y");
            global::Assets.Core.Models.Builder.Rooms.IRoom room = entity.Context.Location.RoomsModel.GetRoom(x, y);
            return room == null
                ? (global::Framework.Legacy.Core.Either.IEither<bool, global::Assets.Core.Models.Builder.Rooms.IRoom>)new global::Framework.Legacy.Core.Either.Left<bool, global::Assets.Core.Models.Builder.Rooms.IRoom>(false)
                : new global::Framework.Legacy.Core.Either.Right<bool, global::Assets.Core.Models.Builder.Rooms.IRoom>(room);
        }
    }
}
