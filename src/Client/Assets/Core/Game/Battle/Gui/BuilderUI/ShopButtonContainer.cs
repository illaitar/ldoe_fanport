// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.ShopButtonContainer
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.BuilderUI
{
    public class ShopButtonContainer : MonoBehaviour
    {
        [SerializeField]
        private GameObject _shopButtonGo;

        [SerializeField]
        private Button _shopButton;

        [SerializeField]
        private CustomText _shopButtonText;

        [SerializeField]
        private Image _shopButtonImage;

        // PORTED_RVA: 0x4caa940
        public Button ShopButton => _shopButton;

        // PORTED_RVA: 0x4caa948
        public void SetActive(bool isActive)
        {
            if (_shopButtonGo.activeSelf != isActive)
            {
                _shopButtonGo.SetActive(isActive);
            }
        }

        // PORTED_RVA: 0x4caa954
        public void SetText(string term)
        {
            _shopButtonText.text = term;
        }

        // PORTED_RVA: 0x4caa96c
        public void SetIcon(Sprite spriteItem)
        {
            _shopButtonImage.sprite = spriteItem;
        }

        // PORTED_RVA: 0x4caa984
        public ShopButtonContainer()
        {
        }
    }
}
