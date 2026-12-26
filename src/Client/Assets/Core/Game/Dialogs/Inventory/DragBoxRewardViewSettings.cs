// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.DragBoxRewardViewSettings
namespace Assets.Core.Game.Dialogs.Inventory
{
    public sealed class DragBoxRewardViewSettings
    {
        // PORTED_RVA: 0x5038d58
        public static readonly DragBoxRewardViewSettings Empty = new DragBoxRewardViewSettings(null, null, 0);

        // PORTED_RVA: 0x5038cdc
        public string ConverterId { get; }

        // PORTED_RVA: 0x5038ce4
        public string ReputationIconId { get; }

        // PORTED_RVA: 0x5038cec
        public int ReputationState { get; }

        // PORTED_RVA: 0x5038cf4
        public int StarState { get; }

        // PORTED_RVA: 0x5038cfc
        public DragBoxRewardViewSettings(string converterId, string reputationIconId, int reputationState, int starState = -1)
        {
            ConverterId = converterId;
            ReputationIconId = reputationIconId;
            ReputationState = reputationState;
            StarState = starState;
        }
    }
}
