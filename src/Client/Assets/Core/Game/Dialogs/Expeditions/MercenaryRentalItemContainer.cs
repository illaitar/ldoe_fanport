// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.MercenaryRentalItemContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using Extensions;

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class MercenaryRentalItemContainer : MonoBehaviour
    {
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private Image _icon;
        [SerializeField]
        private CustomText _label;
        [SerializeField]
        private CustomText _gs;
        [SerializeField]
        private MercenaryFactionController _fractionController;
        [SerializeField]
        private MercenaryRoleController _roleController;
        [SerializeField]
        private StateGroup _rarityState;
        [SerializeField]
        private Button _deleteButton;
        [SerializeField]
        private Button _rentalButton;
        [SerializeField]
        private Button _infoButton;
        [SerializeField]
        private StateGroup _hiredState;

        // PORTED_RVA: 0x5194c28
        public MercenaryFactionController FractionController => _fractionController;

        // PORTED_RVA: 0x5194c30
        public MercenaryRoleController RoleController => _roleController;

        // PORTED_RVA: 0x5194c38
        public Button DeleteButton => _deleteButton;

        // PORTED_RVA: 0x5194c40
        public Button RentalButton => _rentalButton;

        // PORTED_RVA: 0x5194c48
        public Button InfoButton => _infoButton;

        // PORTED_RVA: 0x5194c50
        public void SetActive(bool isActive)
        {
            _root.SetSafeActive(isActive);
        }

        // PORTED_RVA: 0x5194c5c
        public void SetIcon(Sprite spriteItem)
        {
            _icon.sprite = spriteItem;
        }

        // PORTED_RVA: 0x5194c74
        public void SetLabel(string label)
        {
            _label.text = label;
        }

        // PORTED_RVA: 0x5194c8c
        public void SetState(int state)
        {
            _hiredState.State = state;
        }

        // PORTED_RVA: 0x5194ca8
        public void SetGs(string gsValue)
        {
            _gs.text = gsValue;
        }

        // PORTED_RVA: 0x5194cc0
        public void SetRarityState(int state)
        {
            _rarityState.State = state;
        }

        // PORTED_RVA: 0x5194cdc
        public MercenaryRentalItemContainer()
        {
        }
    }
}
