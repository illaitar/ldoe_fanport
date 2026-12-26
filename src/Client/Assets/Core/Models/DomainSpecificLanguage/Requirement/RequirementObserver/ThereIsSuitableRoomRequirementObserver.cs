// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.ThereIsSuitableRoomRequirementObserver
using Assets.Core.Models.Builder.Rooms;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class ThereIsSuitableRoomRequirementObserver : RequirementObserver<ThereIsRoomWithSpecializationsAndGrade>
    {
        private IRoomsModel _roomsModel;

        // PORTED_RVA: 0x47c4434
        public ThereIsSuitableRoomRequirementObserver(IEntity entity, ThereIsRoomWithSpecializationsAndGrade requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47c4494
        protected override void OnAttach()
        {
            _roomsModel = _entity.Context.Location?.RoomsModel;
            if (_roomsModel != null)
            {
                _roomsModel.Changed += OnRoomsModelChanged;
            }
        }

        // PORTED_RVA: 0x47c4638
        private void OnRoomsModelChanged()
        {
            CheckRequirement();
        }

        // PORTED_RVA: 0x47c463c
        private void CheckRequirement()
        {
            if (Check())
            {
                CallCompleted();
            }
            else
            {
                CallIncompleted();
            }
        }

        // PORTED_RVA: 0x47c46d0
        protected override void OnDetach()
        {
            if (_roomsModel != null)
            {
                _roomsModel.Changed -= OnRoomsModelChanged;
            }
        }
    }
}
