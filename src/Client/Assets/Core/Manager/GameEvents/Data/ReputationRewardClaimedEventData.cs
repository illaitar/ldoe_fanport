// PORTED_CLASS: Assets.Core.Manager.GameEvents.Data.ReputationRewardClaimedEventData
namespace Assets.Core.Manager.GameEvents.Data
{
    public sealed class ReputationRewardClaimedEventData : global::Assets.Core.Manager.GameEvents.IGameEventData
    {
        public static class Fields
        {
            // PORTED_RVA: 0x58a8990
            public static readonly global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.ReputationRewardClaimedEventData> ModelId =
                new global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.ReputationRewardClaimedEventData>(e => e.ModelId);
            public static readonly global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.ReputationRewardClaimedEventData> RewardType =
                new global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.ReputationRewardClaimedEventData>(e => global::Assets.Core.Manager.GameEvents.FilterValue.FromEnum(e.RewardType));
            public static readonly global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.ReputationRewardClaimedEventData> LevelIndex =
                new global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.ReputationRewardClaimedEventData>(e => e.LevelIndex);
        }

        public const string Id = "reputation_reward_claimed";
        public readonly string ModelId;
        public readonly global::Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.ReputationRewardInfo.Type RewardType;
        public readonly int LevelIndex;

        // PORTED_RVA: 0x58a8908
        public string EventId => Id;

        // PORTED_RVA: 0x58a8948
        public ReputationRewardClaimedEventData(string modelId, global::Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.ReputationRewardInfo.Type rewardType, int levelIndex)
        {
            ModelId = modelId;
            RewardType = rewardType;
            LevelIndex = levelIndex;
        }
    }
}
