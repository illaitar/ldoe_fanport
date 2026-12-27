// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.NewKitten.ReceivedKittenDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.UI.State;
using Assets.Core.UI.Common.RawImageModel;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Cats.NewKitten
{
    public class ReceivedKittenDialogContainer : MonoBehaviour
    {
        // PORTED_RVA: 0x528a680
        // PORTED_RVA: 0x528a688
        [field: SerializeField]
        public StateElementBase KittenState { get; private set; }
        // PORTED_RVA: 0x528a690
        // PORTED_RVA: 0x528a698
        [field: SerializeField]
        public StateElementBase RankState { get; private set; }
        // PORTED_RVA: 0x528a6a0
        // PORTED_RVA: 0x528a6a8
        [field: SerializeField]
        public StateElementBase GenderState { get; private set; }
        // PORTED_RVA: 0x528a6b0
        // PORTED_RVA: 0x528a6b8
        [field: SerializeField]
        public StateElementBase GrownCatGenderState { get; private set; }
        // PORTED_RVA: 0x528a6c0
        // PORTED_RVA: 0x528a6c8
        [field: SerializeField]
        public CustomText CatExperience { get; private set; }
        // PORTED_RVA: 0x528a6d0
        // PORTED_RVA: 0x528a6d8
        [field: SerializeField]
        public CustomText CatStackName { get; private set; }
        // PORTED_RVA: 0x528a6e0
        // PORTED_RVA: 0x528a6e8
        [field: SerializeField]
        public Button RenameButton { get; private set; }
        // PORTED_RVA: 0x528a6f0
        // PORTED_RVA: 0x528a6f8
        [field: SerializeField]
        public Button RandomNicknameButton { get; private set; }
        // PORTED_RVA: 0x528a700
        // PORTED_RVA: 0x528a708
        [field: SerializeField]
        public CustomText Nickname { get; private set; }
        // PORTED_RVA: 0x528a710
        // PORTED_RVA: 0x528a718
        [field: SerializeField]
        public List<CatRewardItemContainer> RewardsList { get; private set; }
        // PORTED_RVA: 0x528a720
        // PORTED_RVA: 0x528a728
        [field: SerializeField]
        public Transform CatPreviewRoot { get; private set; }
        // PORTED_RVA: 0x528a730
        // PORTED_RVA: 0x528a738
        [field: SerializeField]
        public RawImageModelContainer ModelRenderer { get; private set; }

        // PORTED_RVA: 0x528a740
        public ReceivedKittenDialogContainer()
        {
        }
    }
}
