// PORTED_CLASS: Assets.Core.Game.Dialogs.Radio.RadioDifficultyLevelContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using I2.Loc;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Radio
{
    public class RadioDifficultyLevelContainer : MonoBehaviour
    {
        public StateGroup State;
        public StateGroup ThreatState;
        public StateElementBase MarkerState;
        [Space]
        public Localize DifficultyName;
        [Space]
        public CustomText BasePower;
        public CustomText RecommendedPower;

        // PORTED_RVA: 0x4ecff78
        public RadioDifficultyLevelContainer()
        {
        }
    }
}
