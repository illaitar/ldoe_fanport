// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.Crossbreeding.CrossbreedingCatsDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory.CatHouse;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Cats.Crossbreeding
{
    public class CrossbreedingCatsDialogContainer : MonoBehaviour
    {
        // PORTED_RVA: 0x5291774
        // PORTED_RVA: 0x529177c
        [field: SerializeField]
        public GameObject Root { get; private set; }
        // PORTED_RVA: 0x5291784
        // PORTED_RVA: 0x529178c
        [field: SerializeField]
        public Button CloseButton { get; private set; }
        // PORTED_RVA: 0x5291794
        // PORTED_RVA: 0x529179c
        [field: SerializeField]
        public Button RewardsInfoButton { get; private set; }
        // PORTED_RVA: 0x52917a4
        // PORTED_RVA: 0x52917ac
        [field: SerializeField]
        public Button ShopButton { get; private set; }
        // PORTED_RVA: 0x52917b4
        // PORTED_RVA: 0x52917bc
        [field: SerializeField]
        public CrossbreedingCatContainer MaleCatContainer { get; private set; }
        // PORTED_RVA: 0x52917c4
        // PORTED_RVA: 0x52917cc
        [field: SerializeField]
        public CrossbreedingCatContainer FemaleCatContainer { get; private set; }
        // PORTED_RVA: 0x52917d4
        // PORTED_RVA: 0x52917dc
        [field: SerializeField]
        public RectTransform CurtainPanelPlaceholder { get; private set; }
        // PORTED_RVA: 0x52917e4
        // PORTED_RVA: 0x52917ec
        [field: SerializeField]
        public CatCurtainPanelContainer CurtainPanelContainer { get; private set; }
        // PORTED_RVA: 0x52917f4
        // PORTED_RVA: 0x52917fc
        [field: SerializeField]
        public BreedingCatContainer BreedingCatContainer { get; private set; }
        // PORTED_RVA: 0x5291804
        // PORTED_RVA: 0x529180c
        [field: SerializeField]
        public Button InfoButton { get; private set; }

        // PORTED_RVA: 0x5291814
        public CrossbreedingCatsDialogContainer()
        {
        }
    }
}
