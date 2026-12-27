// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.MercenaryGearScoreController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Barracks
{
    public class MercenaryGearScoreController : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText gsLabel;
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::Assets.Core.Game.UI.State.StateGroup> EvolveStates;

        // PORTED_RVA: 0x52b9b1c
        public void UpdateGearScoreWithMercenary(global::Models.Model.Mercenaries.Mercenary.IMercenary mercenary)
        {
            float gearScore = global::Models.Model.Battler.Description.GearScoreCalculator.CalculateGearScoreSingle(mercenary);
            gsLabel.text = gearScore.ToString(global::System.Globalization.CultureInfo.InvariantCulture);
        }

        // PORTED_RVA: 0x52b9be4
        public void UpdateGearScoreWithValue(string value)
        {
            gsLabel.text = value;
        }

        // PORTED_RVA: 0x52b97c4
        public void UpdateEvolveWithMercenary(global::Models.Model.Mercenaries.Mercenary.IMercenary mercenary, global::Assets.Core.Models.NewMercenaries.Mercenaries mercenaryCollection)
        {
            ClearEvolveStates();
            int grade = mercenary.Grade.Value;
            int index = 0;
            for (; index < grade && index < EvolveStates.Count; index++)
            {
                EvolveStates[index].State = 2;
            }
            if (index >= EvolveStates.Count)
            {
                return;
            }
            if (mercenaryCollection.CheckMercenaryEvolveAvailable(mercenary.Id))
            {
                EvolveStates[index].State = 1;
            }
        }

        // PORTED_RVA: 0x52b99e4
        public void ClearEvolveStates()
        {
            foreach (var state in EvolveStates)
            {
                state.State = 0;
            }
        }

        // PORTED_RVA: 0x52bddd0
        public void ClearGearScore()
        {
            gsLabel.text = string.Empty;
        }

        public MercenaryGearScoreController() { }
    }
}
