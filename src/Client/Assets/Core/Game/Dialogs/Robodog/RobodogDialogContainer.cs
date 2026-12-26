// PORTED_CLASS: Assets.Core.Game.Dialogs.Robodog.RobodogDialogContainer
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.Dialogs.Inventory.DragBoxStorage;
using Assets.Core.Game.UI.State;
using Client.UI.Common;
using Client.UI.Common.ResourceView;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Robodog
{
    public class RobodogDialogContainer : MonoBehaviour
    {
        public GameObject Root;
        public Transform PetRoot;
        public InventorySlotsController Inventory;
        public InventorySlotsController ModulesInventory;
        public HeroRotation HeroRotationComponent;
        public Button ModulesButton;
        public Button DragBoxesButton;
        public Button InfoButton;
        [Space]
        public List<DragBoxStorageItemContainer> DragBoxListInventory;
        public Button TakeDragBoxButton;
        [Space]
        [SerializeField]
        private StatLabelComponent _energy;
        [SerializeField]
        private BarAnimation _barAnimation;
        [SerializeField]
        private Image _debuffBar;
        [SerializeField]
        private StateElementBase _tabState;
        [SerializeField]
        private CustomText _txtChargeHints;

        // PORTED_RVA: 0x4e9bed4
        public void SetTab(RobodogTab tab)
        {
            _tabState.State = (int)tab;
        }

        // PORTED_RVA: 0x4e9c070
        public void SetChargeHint(double amount, double maxAmount, bool isOnStation)
        {
            if (_txtChargeHints == null)
            {
                return;
            }

            string term = null;
            if (amount <= 0.0)
            {
                term = "robodog_inventory_charge_is_off";
            }
            else if (isOnStation)
            {
                term = amount >= maxAmount
                    ? "robodog_inventory_charge_complete"
                    : "robodog_inventory_charge_progress";
            }

            _txtChargeHints.gameObject.SetActive(term != null);
            if (term != null)
            {
                _txtChargeHints.text = LocalizationManager.GetTermTranslation(term);
            }
        }

        // PORTED_RVA: 0x4e9bf08
        public void SetEnergy(float amount, float maxAmount, float decrease, bool isAnimated, bool isGrow)
        {
            if (maxAmount <= 0f)
            {
                return;
            }

            string text = string.Format("{0} / {1}", Mathf.Max(0, (int)amount), (int)(maxAmount - decrease));
            if (isAnimated)
            {
                _energy.Draw(text, isGrow);
            }
            else
            {
                _energy.InitialDraw(text, null);
            }

            _barAnimation.SetValue(Mathf.Clamp01(amount / maxAmount), isAnimated);
            _debuffBar.fillAmount = Mathf.Clamp01(decrease / maxAmount);
        }

        // PORTED_RVA: 0x4e9c658
        public RobodogDialogContainer()
        {
        }
    }
}
