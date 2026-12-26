// PORTED_CLASS: Assets.Core.Game.Dialogs.FurnitureSpecializationDialog.FurnitureSpecializationConditionContainer
using Assets.Core.Game.UI.State;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.FurnitureSpecializationDialog
{
    public class FurnitureSpecializationConditionContainer : MonoBehaviour
    {
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private Image _image;
        [SerializeField]
        private Localize _name;
        [SerializeField]
        private CustomText _amount;
        [SerializeField]
        private Image _amountSlider;
        [SerializeField]
        private StateGroup _state;
        private readonly string _amountText = "{0}/{1}";

        // PORTED_RVA: 0x5178368
        public void SetActive(bool isActive)
        {
            _root.SetSafeActive(isActive);
        }

        // PORTED_RVA: 0x5178374
        public void SetImage(Sprite sprite)
        {
            _image.sprite = sprite;
        }

        // PORTED_RVA: 0x517838c
        public void SetName(string term)
        {
            _name.Term = term;
        }

        // PORTED_RVA: 0x51783a4
        public void SetAmount(double currentAmount, double maxAmount)
        {
            _amount.text = string.Format(_amountText, currentAmount, maxAmount);
            _amountSlider.fillAmount = (float)currentAmount / (float)maxAmount;
        }

        // PORTED_RVA: 0x5178458
        public void SetState(int state)
        {
            _state.State = state;
        }

        // PORTED_RVA: 0x5178474
        public FurnitureSpecializationConditionContainer()
        {
        }
    }
}
