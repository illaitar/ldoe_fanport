// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CategoryBestItemContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public sealed class CategoryBestItemContainer : MonoBehaviour
    {
        // PORTED_RVA: 0x50356b4
        // PORTED_RVA: 0x50356bc
        [field: SerializeField]
        public GameObject Root { get; private set; }

        // PORTED_RVA: 0x50356c4
        // PORTED_RVA: 0x50356cc
        [field: SerializeField]
        public Transform Transform { get; private set; }

        // PORTED_RVA: 0x50356d4
        // PORTED_RVA: 0x50356dc
        [field: SerializeField]
        public Image Image { get; private set; }

        // PORTED_RVA: 0x50356e4
        // PORTED_RVA: 0x50356ec
        [field: SerializeField]
        public StateElementBase AlphaState { get; private set; }

        // PORTED_RVA: 0x50356f4
        // PORTED_RVA: 0x50356fc
        [field: SerializeField]
        public StateElementBase ScaleState { get; private set; }

        // PORTED_RVA: 0x5035704
        // PORTED_RVA: 0x503570c
        [field: SerializeField]
        public Image DurabilityBar { get; private set; }

        // PORTED_RVA: 0x5035714
        // PORTED_RVA: 0x503571c
        [field: SerializeField]
        public GameObject DurabilityGO { get; private set; }

        // PORTED_RVA: 0x5035724
        public CategoryBestItemContainer()
        {
        }
    }
}
