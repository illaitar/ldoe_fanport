// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard.InvestigationBoardItemContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard
{
    public class InvestigationBoardItemContainer : MonoBehaviour
    {
        public GameObject Root;

        [Space]
        public CustomText CaseNameText;
        public CustomText NameText;
        public CustomText WeekText;

        [Space]
        public StateGroup BoardViewType;
        public StateGroup SelectedState;
        public StateGroup ChristmasState;
        public StateGroup FractionState;

        [Space]
        public GameObject DoneGameObject;
        public GameObject LockedGameObject;

        [Space]
        [SerializeField]
        private Button _selfSelectButton;

        // PORTED_RVA: 0x4f87ec4
        // PORTED_RVA: 0x4f88000
        public event Action<InvestigationBoardItemContainer> SelfButtonClicked;

        // PORTED_RVA: 0x4f87e30
        public void AttachSelfButton()
        {
            _selfSelectButton.onClick.AddListener(OnSelfButtonClicked);
        }

        // PORTED_RVA: 0x4f8855c
        private void OnSelfButtonClicked()
        {
            SelfButtonClicked?.Invoke(this);
        }

        // PORTED_RVA: 0x4f87f70
        public void DetachSelfButton()
        {
            _selfSelectButton.onClick.RemoveListener(OnSelfButtonClicked);
        }
    }
}
