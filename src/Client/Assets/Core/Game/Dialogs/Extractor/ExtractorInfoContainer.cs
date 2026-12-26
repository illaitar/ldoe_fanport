// PORTED_CLASS: Assets.Core.Game.Dialogs.Extractor.ExtractorInfoContainer
using System.Collections.Generic;
using Assets.Core.Game.UI.State;
using I2.Loc;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Extractor
{
    public class ExtractorInfoContainer : MonoBehaviour
    {
        // PORTED_RVA: 0x517fd54
        // PORTED_RVA: 0x517fd5c
        [field: SerializeField]
        public CustomText LevelText { get; private set; }

        // PORTED_RVA: 0x517fd64
        // PORTED_RVA: 0x517fd6c
        [field: SerializeField]
        public Localize ExtractorName { get; private set; }

        // PORTED_RVA: 0x517fd74
        // PORTED_RVA: 0x517fd7c
        [field: SerializeField]
        public Localize DifficultyTerm { get; private set; }

        // PORTED_RVA: 0x517fd84
        // PORTED_RVA: 0x517fd8c
        [field: SerializeField]
        public StateElementBase DifficultyTermState { get; private set; }

        // PORTED_RVA: 0x517fd94
        // PORTED_RVA: 0x517fd9c
        [field: SerializeField]
        public List<ExtractorRewardCell> RewardCellList { get; private set; }

        // PORTED_RVA: 0x517fda4
        public ExtractorInfoContainer()
        {
        }
    }
}
