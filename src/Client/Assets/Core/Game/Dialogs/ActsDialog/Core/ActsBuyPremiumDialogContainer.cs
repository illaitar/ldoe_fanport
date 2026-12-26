// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.Core.ActsBuyPremiumDialogContainer
using Assets.Core.Game.UI.State;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.ActsDialog.Core
{
    public class ActsBuyPremiumDialogContainer : MonoBehaviour
    {
        [SerializeField]
        private Localize _title;
        [SerializeField]
        private Localize _description;
        [SerializeField]
        private Image _image;
        [SerializeField]
        private RectTransform _imageRectTransform;
        [Space]
        [SerializeField]
        private Button _buyButton;
        [SerializeField]
        private StateGameObject _saleState;
        [SerializeField]
        private CustomText _saleLabel;
        [SerializeField]
        private GameObject _priceIconGo;
        [SerializeField]
        private Image _priceIcon;
        [SerializeField]
        private CustomText _priceAmount;
        [Space]
        [SerializeField]
        private Transform itemsRoot;
        [SerializeField]
        private CustomText _comingSoonLabel;
        [SerializeField]
        private StateGameObject _comingSoonState;

        // PORTED_RVA: 0x52eb218
        public Button BuyButton => _buyButton;

        // PORTED_RVA: 0x52eb220
        public Transform ItemsRoot => itemsRoot;

        // PORTED_RVA: 0x52ea404
        public void SetTitle(string title)
        {
            _title.SetTerm(title);
        }

        // PORTED_RVA: 0x52ea41c
        public void SetDescription(string description)
        {
            _description.SetTerm(description);
        }

        // PORTED_RVA: 0x52ea434
        public void SetImage(Sprite sprite, float offsetX, float offsetY)
        {
            _image.sprite = sprite;
            _imageRectTransform.anchoredPosition = new Vector2(offsetX, offsetY);
        }

        // PORTED_RVA: 0x52ea47c
        public void SetPriceIcon(Sprite sprite)
        {
            if (sprite == null || _priceIcon == null)
            {
                _priceIconGo.SetSafeActive(false);
                return;
            }

            _priceIconGo.SetSafeActive(true);
            _priceIcon.sprite = sprite;
        }

        // PORTED_RVA: 0x52ea554
        public void SetPriceAmount(string amount)
        {
            _priceAmount.text = amount;
        }

        // PORTED_RVA: 0x52ea67c
        public void SetComingSoon(bool active, string label)
        {
            _comingSoonState.State = !active ? 1 : 0;
            if (!active)
            {
                return;
            }

            _comingSoonLabel.text = label;
        }

        // PORTED_RVA: 0x52eab68
        public void DrawSale(bool active, string label)
        {
            _saleState.State = !active ? 1 : 0;
            if (!active)
            {
                return;
            }

            _saleLabel.text = label;
        }

        // PORTED_RVA: 0x52eb228
        public ActsBuyPremiumDialogContainer()
        {
        }
    }
}
