// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.DiaryNoteUnlockedRequirementObserver
using Assets.Core.Models.Diaries;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Client.Models.References;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class DiaryNoteUnlockedRequirementObserver : RequirementObserver<DiaryNoteUnlockedRequirement>
    {
        private readonly DiaryDescription _diaryDescription;
        private readonly Player _player;

        // PORTED_RVA: 0x478c018
        public DiaryNoteUnlockedRequirementObserver(IEntity entity, DiaryNoteUnlockedRequirement requirement)
            : base(entity, requirement)
        {
            _player = _entity.Context.Player;
            _diaryDescription = References.Instance.Diaries[_requirement.DiaryId];
        }

        // PORTED_RVA: 0x478c184
        protected override void OnAttach()
        {
            _diaryDescription.AddOnChange(_player, OnChanged);
        }

        // PORTED_RVA: 0x478c218
        private void OnChanged(int oldValue, int newValue)
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x478c260
        protected override void OnDetach()
        {
            _diaryDescription.RemoveOnChange(_player, OnChanged);
        }
    }
}
