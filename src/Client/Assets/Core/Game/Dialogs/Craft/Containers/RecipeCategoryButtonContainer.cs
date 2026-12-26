// PORTED_CLASS: Assets.Core.Game.Dialogs.Craft.Containers.RecipeCategoryButtonContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using UnityEngine;
using UnityEngine.UI;
using Assets.Core.Game.UI.State;

namespace Assets.Core.Game.Dialogs.Craft.Containers
{
    public class RecipeCategoryButtonContainer : MonoBehaviour
    {
        [SerializeField]
        private StateGroup _enabledStateGroup;
        [SerializeField]
        private Image _iconImage;
        [SerializeField]
        private Button _button;

        public Button Button
        {
            // PORTED_RVA: 0x5221efc
            get => _button;
        }

        // PORTED_RVA: 0x521f48c
        public void SetEnabledState(bool isEnabled)
        {
            _enabledStateGroup.State = isEnabled ? 1 : 0;
        }

        // PORTED_RVA: 0x521f474
        public void SetIcon(Sprite spriteItem)
        {
            _iconImage.sprite = spriteItem;
        }

        // PORTED_RVA: 0x5221f04
        public RecipeCategoryButtonContainer()
        {
        }
    }
}
