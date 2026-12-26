// PORTED_CLASS: Assets.Core.Game.Dialogs.Craft.Containers.DescriptionResourceCostsContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using UnityEngine;
using Assets.Core.Manager;
using Assets.Core.Game.Dialogs.Craft.Controllers;

namespace Assets.Core.Game.Dialogs.Craft.Containers
{
    public class DescriptionResourceCostsContainer : MonoBehaviour
    {
        [SerializeField]
        private List<DescriptionResourceCostController> Items;
        private int _lastIndex;

        // PORTED_RVA: 0x521dd00
        public void Init(GameManager manager)
        {
            foreach (var item in Items)
            {
                item.Init(manager);
                item.gameObject.SetActive(false);
            }
        }

        // PORTED_RVA: 0x5221de0
        public DescriptionResourceCostController AddItem()
        {
            var item = Items[_lastIndex++];
            item.gameObject.SetActive(true);
            return item;
        }

        // PORTED_RVA: 0x5221e64
        public void RemoveLast()
        {
            _lastIndex--;
            Items[_lastIndex].gameObject.SetActive(false);
        }

        // PORTED_RVA: 0x521de80
        public void Dispose()
        {
            foreach (var item in Items)
            {
                item.Dispose();
            }
        }

        // PORTED_RVA: 0x5221edc
        public DescriptionResourceCostsContainer()
        {
        }
    }
}
