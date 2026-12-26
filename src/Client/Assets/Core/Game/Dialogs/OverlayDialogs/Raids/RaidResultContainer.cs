// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Raids.RaidResultContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Raids
{
    public class RaidResultContainer : MonoBehaviour
    {
        [SerializeField]
        private Transform _transform;
        [SerializeField]
        private CustomText _dateText;
        [SerializeField]
        private List<RaidedItemController> _items;
        [SerializeField]
        private GameObject _itemsGo;
        [SerializeField]
        private CustomText _moreCountLabel;

        public CustomText DateText
        {
            // PORTED_RVA: 0x4f6f368
            get => _dateText;
        }

        public List<RaidedItemController> Items
        {
            // PORTED_RVA: 0x4f6f370
            get => _items;
        }

        public GameObject ItemsGo
        {
            // PORTED_RVA: 0x4f6f378
            get => _itemsGo;
        }

        public Transform Transform
        {
            // PORTED_RVA: 0x4f6f380
            get => _transform;
        }

        public CustomText MoreCountLabel
        {
            // PORTED_RVA: 0x4f6f388
            get => _moreCountLabel;
        }

        // PORTED_RVA: 0x4f6f390
        public RaidResultContainer()
        {
        }
    }
}
