// PORTED_CLASS: Client.Models.Bestiary.BestiaryQuestInfo
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Models.QuestsNew;

namespace Client.Models.Bestiary
{
    public struct BestiaryQuestInfo
    {
        // PORTED_RVA: 0x4d8d8d0
        public IQuestInfo QuestInfo { get; }

        // PORTED_RVA: 0x4d8d8d8
        public IRewardInfo RewardInfo { get; }

        // PORTED_RVA: 0x4d8d8e0
        public bool IsAwarded { get; }

        // PORTED_RVA: 0x4d8d400
        public BestiaryQuestInfo(IQuestInfo questInfo, IRewardInfo rewardInfo, bool isAwarded)
        {
            QuestInfo = questInfo;
            RewardInfo = rewardInfo;
            IsAwarded = isAwarded;
        }
    }
}
