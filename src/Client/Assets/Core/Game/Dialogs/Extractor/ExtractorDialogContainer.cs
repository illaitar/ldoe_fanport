// PORTED_CLASS: Assets.Core.Game.Dialogs.Extractor.ExtractorDialogContainer
using System.Collections.Generic;
using Assets.Core.Game.UI.State;
using Assets.Core.UI.Common.ResourceView;
using Assets.Core.UI.Common.TimerView.View;
using Client.UI.Common.ClickHoldController;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Extractor
{
    public class ExtractorDialogContainer : MonoBehaviour
    {
        // PORTED_RVA: 0x517ea90
        // PORTED_RVA: 0x517ea98
        [field: SerializeField]
        public GameObject Root { get; private set; }

        // PORTED_RVA: 0x517eaa0
        // PORTED_RVA: 0x517eaa8
        [field: SerializeField]
        public Button CloseButton { get; private set; }

        // PORTED_RVA: 0x517eab0
        // PORTED_RVA: 0x517eab8
        [field: SerializeField]
        public Button InfoButton { get; private set; }

        // PORTED_RVA: 0x517eac0
        // PORTED_RVA: 0x517eac8
        [field: SerializeField]
        public ResourceView CurrencyResourceView { get; private set; }

        // PORTED_RVA: 0x517ead0
        // PORTED_RVA: 0x517ead8
        [field: SerializeField]
        public GuiClickController CurrencyResourceGuiClickController { get; private set; }

        // PORTED_RVA: 0x517eae0
        // PORTED_RVA: 0x517eae8
        [field: SerializeField]
        public ExtractorInfoContainer InfoContainer { get; private set; }

        // PORTED_RVA: 0x517eaf0
        // PORTED_RVA: 0x517eaf8
        [field: SerializeField]
        public List<ExtractorDifficultyContainer> DifficultyContainers { get; private set; }

        // PORTED_RVA: 0x517eb00
        // PORTED_RVA: 0x517eb08
        [field: SerializeField]
        [field: Space]
        public StateElementBase TipsState { get; private set; }

        // PORTED_RVA: 0x517eb10
        // PORTED_RVA: 0x517eb18
        [field: SerializeField]
        [field: Space]
        public StateElementBase TipsTimerState { get; private set; }

        // PORTED_RVA: 0x517eb20
        // PORTED_RVA: 0x517eb28
        [field: SerializeField]
        [field: Space]
        public Button RefreshButton { get; private set; }

        // PORTED_RVA: 0x517eb30
        // PORTED_RVA: 0x517eb38
        [field: SerializeField]
        public Button StartButton { get; private set; }

        // PORTED_RVA: 0x517eb40
        // PORTED_RVA: 0x517eb48
        [field: SerializeField]
        public Button UpgradeButton { get; private set; }

        // PORTED_RVA: 0x517eb50
        // PORTED_RVA: 0x517eb58
        [field: SerializeField]
        public StateElementBase ButtonsState { get; private set; }

        // PORTED_RVA: 0x517eb60
        // PORTED_RVA: 0x517eb68
        [field: SerializeField]
        public StateElementBase LockButtonsLabelState { get; private set; }

        // PORTED_RVA: 0x517eb70
        // PORTED_RVA: 0x517eb78
        [field: SerializeField]
        [field: Space]
        public StateElementBase RefreshLimitsState { get; private set; }

        // PORTED_RVA: 0x517eb80
        // PORTED_RVA: 0x517eb88
        [field: SerializeField]
        public CustomText RefreshLimitsText { get; private set; }

        // PORTED_RVA: 0x517eb90
        // PORTED_RVA: 0x517eb98
        [field: SerializeField]
        public CustomText RefreshCost { get; private set; }

        // PORTED_RVA: 0x517eba0
        // PORTED_RVA: 0x517eba8
        [field: SerializeField]
        public Image RefreshCostResourceIcon { get; private set; }

        // PORTED_RVA: 0x517ebb0
        // PORTED_RVA: 0x517ebb8
        [field: SerializeField]
        public TimerView TimerView { get; private set; }

        // PORTED_RVA: 0x517ebc0
        public ExtractorDialogContainer()
        {
        }
    }
}
