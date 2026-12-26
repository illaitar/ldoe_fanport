// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.DiaryNoteUnlockedRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class DiaryNoteUnlockedRequirement : Requirement
    {
        private readonly string _diaryId;
        private readonly int _noteIndex;

        // PORTED_RVA: 0x475847c
        public string DiaryId => _diaryId;

        // PORTED_RVA: 0x4758484
        public DiaryNoteUnlockedRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _diaryId = descrNode.GetString("diary_id", "");
            _noteIndex = descrNode.GetInt("note_index", 0);
        }

        // PORTED_RVA: 0x4758568
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return References.Instance.Diaries[_diaryId].IsNoteUnlocked(entity.Context.Player, _noteIndex);
        }
    }
}
