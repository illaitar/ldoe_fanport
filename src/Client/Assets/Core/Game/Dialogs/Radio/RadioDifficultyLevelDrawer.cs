// PORTED_CLASS: Assets.Core.Game.Dialogs.Radio.RadioDifficultyLevelDrawer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Radio.RadioStates;

namespace Assets.Core.Game.Dialogs.Radio
{
    public static class RadioDifficultyLevelDrawer
    {
        private const int LockedLevelState = 0;
        private const int UnlockedLevelStateOffset = 1;
        private const int MarkerNoneState = 0;
        private const int MarkerLockState = 1;
        private const int MarkerCheckState = 2;
        private const string BasePowerStub = "—";

        // PORTED_RVA: 0x4eca2c0
        public static void Draw(RadioDifficultyLevelContainer card, RadioDefenceModel model, int level, int basePower)
        {
            RadioDefenceDifficultyDescription difficulty = model.ViewDescription.Difficulties[level];
            bool unlocked = model.IsUnlocked(level);
            card.State.State = unlocked ? level + UnlockedLevelStateOffset : LockedLevelState;
            card.ThreatState.State = level + UnlockedLevelStateOffset;
            if (card.MarkerState != null)
            {
                card.MarkerState.State = model.SelectedLevel == level
                    ? MarkerCheckState
                    : (unlocked ? MarkerNoneState : MarkerLockState);
            }

            card.DifficultyName.SetTerm(difficulty.NameTerm);
            card.BasePower.text = basePower > 0 ? basePower.ToString() : BasePowerStub;
            card.RecommendedPower.text = difficulty.RecommendedPower.ToString();
        }
    }
}
