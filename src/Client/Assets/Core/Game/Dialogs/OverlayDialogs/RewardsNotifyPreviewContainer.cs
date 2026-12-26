// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RewardsNotifyPreviewContainer
using System.Collections.Generic;
using Assets.Core.Game.Shop.RewardInfo;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class RewardsNotifyPreviewContainer : MonoBehaviour
    {
        // PORTED_RVA: 0x4f1837c
        [field: SerializeField]
        public CustomText Caption { get; private set; }

        // PORTED_RVA: 0x4f1838c
        [field: SerializeField]
        public CustomText Description { get; private set; }

        // PORTED_RVA: 0x4f1839c
        [field: SerializeField]
        public Button CloseButton { get; private set; }

        // PORTED_RVA: 0x4f183ac
        [field: SerializeField]
        public RectTransform RewardsRoot { get; private set; }

        // PORTED_RVA: 0x4f183bc
        [field: SerializeField]
        public List<RewardCell> Rewards { get; private set; }

        // PORTED_RVA: 0x4f183cc
        public RewardsNotifyPreviewContainer()
        {
        }
    }
}
