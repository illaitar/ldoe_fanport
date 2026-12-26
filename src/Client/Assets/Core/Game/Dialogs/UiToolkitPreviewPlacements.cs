// PORTED_CLASS: Assets.Core.Game.Dialogs.UiToolkitPreviewPlacements
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;

namespace Assets.Core.Game.Dialogs
{
    public static class UiToolkitPreviewPlacements
    {
        // PORTED_RVA: 0x4d4565c
        public static UiToolkitPreviewPlacement GetPreviewPlacement(this IUiToolkitPreviewPlacements placements, int state)
        {
            if (placements == null)
            {
                return UiToolkitPreviewPlacement.Default;
            }

            return state switch
            {
                0 => placements.PreviewChar,
                1 => placements.PreviewBike,
                2 => placements.PreviewPuppy,
                3 => placements.PreviewFurniture,
                4 => placements.PreviewWeapon,
                5 => placements.PreviewDogEquipment,
                6 => placements.PreviewAtv,
                _ => UiToolkitPreviewPlacement.Default,
            };
        }

        // PORTED_RVA: 0x4d459b0
        public static float GetPreviewScale(this IUiToolkitPreviewPlacements placements, int state, string rewardId)
        {
            UiToolkitPreviewRewardPlacement rewardPlacement = FindRewardPlacement(placements, rewardId);
            if (rewardPlacement != null && rewardPlacement.Placement.Scale > 0f)
            {
                return rewardPlacement.Placement.Scale;
            }

            float scale = placements.GetPreviewPlacement(state).Scale;
            return scale > 0f ? scale : 1f;
        }

        // PORTED_RVA: 0x4d45b64
        public static UiToolkitPreviewPosition GetPreviewPosition(this IUiToolkitPreviewPlacements placements, int state, string rewardId)
        {
            UiToolkitPreviewRewardPlacement rewardPlacement = FindRewardPlacement(placements, rewardId);
            if (rewardPlacement != null && rewardPlacement.Placement.Position.IsSet)
            {
                return rewardPlacement.Placement.Position;
            }

            return placements.GetPreviewPlacement(state).Position;
        }

        // PORTED_RVA: 0x4d459fc
        private static UiToolkitPreviewRewardPlacement FindRewardPlacement(IUiToolkitPreviewPlacements placements, string rewardId)
        {
            if (placements == null || string.IsNullOrEmpty(rewardId))
            {
                return null;
            }

            List<UiToolkitPreviewRewardPlacement> previewRewards = placements.PreviewRewards;
            if (previewRewards == null)
            {
                return null;
            }

            for (int i = 0; i < previewRewards.Count; i++)
            {
                UiToolkitPreviewRewardPlacement reward = previewRewards[i];
                if (reward != null && reward.RewardId == rewardId)
                {
                    return reward;
                }
            }

            return null;
        }
    }
}
