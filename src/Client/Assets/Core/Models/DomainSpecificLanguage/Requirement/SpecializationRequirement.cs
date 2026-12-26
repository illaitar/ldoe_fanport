// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.SpecializationRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class SpecializationRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RoomRequirement
    {
        private readonly string _specialization;

        // PORTED_RVA: 0x4778374
        public SpecializationRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _specialization = global::Extensions.RawNodeExtension.GetString(descrNode, "specialization", string.Empty);
        }

        // PORTED_RVA: 0x4778400
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            global::Framework.Legacy.Core.Either.IEither<bool, global::Assets.Core.Models.Builder.Rooms.IRoom> either = FindRoom(entity, arguments);
            if (!either.IsRight)
            {
                return false;
            }
            return either.AsRight.GetRoomInfo().Item1 == _specialization;
        }
    }
}
