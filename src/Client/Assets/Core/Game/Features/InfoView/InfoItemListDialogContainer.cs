// PORTED_CLASS: Assets.Core.Game.Features.InfoView.InfoItemListDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.UI.State;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Features.InfoView
{
    public class InfoItemListDialogContainer : MonoBehaviour
    {
        [field: SerializeField]
        public GameObject Root { get; private set; }

        [field: SerializeField]
        public Localize SubTitle { get; private set; }

        [field: SerializeField]
        public Localize BottomTip { get; private set; }

        [field: SerializeField]
        public StateRectTransform BottomTipState { get; private set; }

        [field: SerializeField]
        public List<RewardCell> ViewList { get; private set; }

        [field: SerializeField]
        public Transform ViewContainer { get; private set; }

        [field: SerializeField]
        public Transform ViewsRoot { get; private set; }

        [field: SerializeField]
        public StateGroup CloseButtonsInteractableState { get; private set; }

        [field: SerializeField]
        public CustomText InteractableDelayTimerAmount { get; private set; }

        [field: SerializeField]
        public CustomText HeaderCaption { get; private set; }

        [field: SerializeField]
        public InfoItemListOSAAdapter OsaAdapter { get; private set; }

        [field: SerializeField]
        public InfoItemListRowView RowPrefab { get; private set; }

        [field: SerializeField]
        public int ItemsPerRow { get; private set; }

        // PORTED_RVA: 0x4866abc
        public void UpdateBottomTip(string bottomTip)
        {
            bool isEmpty = string.IsNullOrEmpty(bottomTip);
            BottomTip.gameObject.SetSafeActive(!isEmpty);
            BottomTipState.State = isEmpty ? 0 : 1;
            if (!isEmpty)
            {
                BottomTip.SetTerm(bottomTip);
            }
        }

        // PORTED_RVA: 0x4866a48
        public void UpdateSubtitle(string subtitle)
        {
            bool isEmpty = string.IsNullOrEmpty(subtitle);
            SubTitle.gameObject.SetSafeActive(!isEmpty);
            if (!isEmpty)
            {
                SubTitle.SetTerm(subtitle);
            }
        }

        // PORTED_RVA: 0x4868388
        public InfoItemListDialogContainer()
        {
            ItemsPerRow = 6;
        }
    }
}
