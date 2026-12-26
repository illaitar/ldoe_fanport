// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.DragBoxRewardViewData
namespace Assets.Core.Game.Dialogs.Inventory
{
    public readonly struct DragBoxRewardViewData
    {
        // PORTED_RVA: 0x5037ccc
        public static readonly DragBoxRewardViewData Hidden = new DragBoxRewardViewData();

        // PORTED_RVA: 0x5037c54
        public bool ShowReputation { get; }

        // PORTED_RVA: 0x5037c5c
        public int ReputationPoints { get; }

        // PORTED_RVA: 0x5037c64
        public bool ShowGrade { get; }

        // PORTED_RVA: 0x5037c6c
        public int GradeState { get; }

        // PORTED_RVA: 0x5037c74
        public bool ShowTimeLimit { get; }

        // PORTED_RVA: 0x5037c7c
        public string ReputationIconId { get; }

        // PORTED_RVA: 0x5037c84
        public int ReputationState { get; }

        // PORTED_RVA: 0x5037c8c
        public DragBoxRewardViewData(bool showReputation, int reputationPoints, bool showGrade, int gradeState, bool showTimeLimit, string reputationIconId, int reputationState)
        {
            ShowReputation = showReputation;
            ReputationPoints = reputationPoints;
            ShowGrade = showGrade;
            GradeState = gradeState;
            ShowTimeLimit = showTimeLimit;
            ReputationIconId = reputationIconId;
            ReputationState = reputationState;
        }
    }
}
