// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.CollectionContainer
using Assets.Core.Game.Dialogs.Craft.Controllers;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Building.Views;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Containers
{
    public class CollectionContainer : BaseCollectionContainer, IBlueprintIcon
    {
        [SpaceAttribute]
        public Image BlueprintBack;
        public Image BlueprintIcon;
        [SpaceAttribute]
        [SerializeField]
        private GameObject LockedPanelObject;
        [SerializeField]
        private CustomText LockedText;
        [SerializeField]
        private StateGameObject CommunicationLockedState;
        [SerializeField]
        private StateGroup IconLockedState;
        [SerializeField]
        private CustomText WaterText;
        [SerializeField]
        private CustomText ElectricityText;
        [SerializeField]
        private StateGroup _contentModeStateGroup;
        [SpaceAttribute]
        [SerializeField]
        private LabelNotifyController _failNotification;
        private const int IconContentMode = 0;

        // PORTED_RVA: 0x5143e58
        public void SetupBlueprintIcon(CollectionView collectionView, GameManager manager)
        {
            if (BlueprintIcon != null)
            {
                _contentModeStateGroup.State = IconContentMode;
                BlueprintBack.enabled = !collectionView.HideBackground;
                BlueprintIcon.sprite = manager.LoadManager.GetSprite(collectionView.Sprite);
                BlueprintIcon.transform.localScale = Vector3.one * collectionView.SpriteSize;
                BlueprintIcon.SetNativeSize();
            }
        }

        // PORTED_RVA: 0x5143fcc
        public void UpdateLockedPanelView(bool isAvailable, int iconState, string text)
        {
            CommunicationLockedState.State = isAvailable ? 0 : 1;
            IconLockedState.State = iconState;
            LockedText.text = text;
        }

        // PORTED_RVA: 0x5144034
        public void UpdateLockedPanelView(bool isAvailable, string text, int waterAmount, int electricityAmount)
        {
            int iconState = waterAmount > 0 && electricityAmount > 0 ? 3 : electricityAmount > 0 ? 2 : waterAmount > 0 ? 1 : 0;
            UpdateLockedPanelView(isAvailable, iconState, text);
            SetCommunicationText(waterAmount, electricityAmount);
        }

        // PORTED_RVA: 0x514408c
        private void SetCommunicationText(int waterAmount, int electricityAmount)
        {
            WaterText.text = waterAmount.ToString();
            ElectricityText.text = electricityAmount.ToString();
        }

        // PORTED_RVA: 0x51440f4
        public void ShowFailNotification(string label)
        {
            if (_failNotification != null)
            {
                _failNotification.Show(label);
            }
        }

        // PORTED_RVA: 0x514418c
        public CollectionContainer()
        {
        }
    }
}
