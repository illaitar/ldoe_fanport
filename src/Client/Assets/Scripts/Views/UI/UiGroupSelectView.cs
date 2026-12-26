// PORTED_CLASS: Assets.Scripts.Views.UI.UiGroupSelectView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Core.Sync.Views.Ui;
using UnityEngine;

namespace Assets.Scripts.Views.UI
{
    public class UiGroupSelectView : MonoBehaviour
    {
        [SerializeField]
        private List<UiSelectView> _items;

        public List<UiSelectView> Items
        {
            // PORTED_RVA: 0x53cf5a4
            get => _items;
        }

        // PORTED_RVA: 0x53cf5ac
        public UiGroupSelectView()
        {
        }
    }
}
