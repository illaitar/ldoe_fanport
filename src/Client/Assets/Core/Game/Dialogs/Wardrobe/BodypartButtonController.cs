// PORTED_CLASS: Assets.Core.Game.Dialogs.Wardrobe.BodypartButtonController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Models.NPC.UI.Claim;
using Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Wardrobe
{
    public class BodypartButtonController : ControllerBase, ISelectedItem
    {
        [SerializeField]
        private BodypartButtonContainer Container;
        [SerializeField]
        private Button _button;

        // PORTED_RVA: 0x4f043c8
        // PORTED_RVA: 0x4f04478
        public event Action<ISelectedItem> Selected;

        // PORTED_RVA: 0x4f04528
        public void Init()
        {
            _button.onClick.AddListener(OnClick);
        }

        // PORTED_RVA: 0x4f045b8
        private void OnClick()
        {
            Selected?.Invoke(this);
        }

        // PORTED_RVA: 0x4f045d8
        public void Select()
        {
            Selected?.Invoke(this);
        }

        // PORTED_RVA: 0x4f045f8
        public void OnSelected(ISelectedItem item)
        {
            Container.Selection.SetSafeActive(ReferenceEquals(item, this));
        }

        // PORTED_RVA: 0x4f04630
        public void DeSelect()
        {
            Container.Selection.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4f04650
        public override void Dispose()
        {
            _button.onClick.RemoveAllListeners();
        }

        // PORTED_RVA: 0x4f04674
        public BodypartButtonController()
        {
        }
    }
}
