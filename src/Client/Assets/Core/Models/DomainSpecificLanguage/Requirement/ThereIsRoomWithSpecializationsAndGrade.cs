// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ThereIsRoomWithSpecializationsAndGrade
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class ThereIsRoomWithSpecializationsAndGrade : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RoomRequirement
    {
        private readonly global::System.Collections.Generic.List<string> _specializations;
        private readonly int _minGrade;
        private readonly global::Assets.Core.Models.Comprasion.IComparison _operation;

        // PORTED_RVA: 0x477bb48
        public ThereIsRoomWithSpecializationsAndGrade(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _specializations = global::Extensions.RawNodeExtension.GetStringList(descrNode, "specializations");
            _minGrade = global::Extensions.RawNodeExtension.GetInt(descrNode, "min_grade", 0);
            global::System.Collections.Generic.Dictionary<string, object> defaultNode = new global::System.Collections.Generic.Dictionary<string, object>
            {
                { "type", ">=" }
            };
            _operation = BuildTyped<global::Assets.Core.Models.Comprasion.IComparison>(global::Extensions.RawNodeExtension.TryGetNode(descrNode, "operation", defaultNode));
        }

        // PORTED_RVA: 0x477bce8
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            if (entity.Context.Location?.RoomsModel == null)
            {
                return false;
            }

            foreach (global::Assets.Core.Models.Builder.Rooms.IRoom room in entity.Context.Location.RoomsModel)
            {
                (string specialization, int grade) = room.GetRoomInfo();
                if ((_specializations.Contains(specialization) || _specializations.Count == 0) && _operation.Check(grade, _minGrade))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
