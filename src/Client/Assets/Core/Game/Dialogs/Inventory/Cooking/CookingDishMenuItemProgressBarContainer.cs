// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Cooking.CookingDishMenuItemProgressBarContainer
using Assets.Core.Game.UI.State;
using Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Cooking
{
    public class CookingDishMenuItemProgressBarContainer : MonoBehaviour
    {
        [SerializeField]
        private StateGroup _statusStateGroup;
        [SerializeField]
        private Image _progressFillImage;

        // PORTED_RVA: 0x5100b3c
        public StateGroup StatusStateGroup => _statusStateGroup;

        // PORTED_RVA: 0x5100b44
        public Image ProgressFillImage => _progressFillImage;

        // PORTED_RVA: 0x5100a34
        public void UpdateProgressFill(double progress)
        {
            _progressFillImage.fillAmount = Mathf.Clamp01((float)progress);
        }

        // PORTED_RVA: 0x51005c0
        public void Prepare()
        {
            gameObject.SetSafeActive(true);
            _statusStateGroup.State = 0;
            _progressFillImage.fillAmount = 0f;
        }

        // PORTED_RVA: 0x5100a50
        public void FinishRecipe()
        {
            gameObject.SetSafeActive(true);
            _statusStateGroup.State = 1;
            _progressFillImage.fillAmount = 1f;
        }

        // PORTED_RVA: 0x5100aa0
        public void SetDisable()
        {
            gameObject.SetSafeActive(true);
            _statusStateGroup.State = 0;
            _progressFillImage.fillAmount = 0f;
            gameObject.SetSafeActive(false);
        }

        // PORTED_RVA: 0x5100b4c
        public CookingDishMenuItemProgressBarContainer()
        {
        }
    }
}
