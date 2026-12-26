// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.DiaryNoteUnlockReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class DiaryNoteUnlockReward : Reward
    {
        private readonly string _diaryId;
        private readonly int _noteIndex;

        // PORTED_RVA: 0x46e57dc
        public DiaryNoteUnlockReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _diaryId = descrNode.GetString("diary_id", "");
            _noteIndex = descrNode.GetInt("note_index");
        }

        // PORTED_RVA: 0x46e58a4
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            Player player = (Player)entity;
            player.References.Diaries[_diaryId].UnlockNote(player, _noteIndex);
            return new EmptyRewardResult(Type);
        }
    }
}
