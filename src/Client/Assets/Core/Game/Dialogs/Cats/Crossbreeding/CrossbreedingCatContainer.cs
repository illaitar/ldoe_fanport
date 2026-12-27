// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.Crossbreeding.CrossbreedingCatContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Cats.NewKitten;
using Assets.Core.Game.UI.State;
using Assets.Core.UI.Common.RawImageModel;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Cats.Crossbreeding
{
    public class CrossbreedingCatContainer : MonoBehaviour
    {
        // PORTED_RVA: 0x528e3b4
        // PORTED_RVA: 0x528e3bc
        [field: SerializeField]
        public StateElementBase CatPanelState { get; private set; }
        // PORTED_RVA: 0x528e3c4
        // PORTED_RVA: 0x528e3cc
        [field: SerializeField]
        public StateElementBase RankState { get; private set; }
        // PORTED_RVA: 0x528e3d4
        // PORTED_RVA: 0x528e3dc
        [field: SerializeField]
        public StateElementBase GenderState { get; private set; }
        // PORTED_RVA: 0x528e3e4
        // PORTED_RVA: 0x528e3ec
        [field: SerializeField]
        public Transform CatPreviewRoot { get; private set; }
        // PORTED_RVA: 0x528e3f4
        // PORTED_RVA: 0x528e3fc
        [field: SerializeField]
        public RawImageModelContainer ModelRenderer { get; private set; }
        // PORTED_RVA: 0x528e404
        // PORTED_RVA: 0x528e40c
        [field: SerializeField]
        public CustomText Name { get; private set; }
        // PORTED_RVA: 0x528e414
        // PORTED_RVA: 0x528e41c
        [field: SerializeField]
        public CustomText Experience { get; private set; }
        // PORTED_RVA: 0x528e424
        // PORTED_RVA: 0x528e42c
        [field: SerializeField]
        public Button AppearanceCheckBox { get; private set; }
        // PORTED_RVA: 0x528e434
        // PORTED_RVA: 0x528e43c
        [field: SerializeField]
        public Button SelectCatButton { get; private set; }
        // PORTED_RVA: 0x528e444
        // PORTED_RVA: 0x528e44c
        [field: SerializeField]
        public Button ChangeCatButton { get; private set; }
        // PORTED_RVA: 0x528e454
        // PORTED_RVA: 0x528e45c
        [field: SerializeField]
        public List<CatRewardItemContainer> RewardsList { get; private set; }

        // PORTED_RVA: 0x528e464
        public CrossbreedingCatContainer()
        {
        }
    }
}
