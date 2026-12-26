// PORTED_CLASS: Assets.Core.Game.Dialogs.FurnitureSpecializationDialog.FurnitureSpecializationRewardContainer
using System;
using Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.FurnitureSpecializationDialog
{
    public class FurnitureSpecializationRewardContainer : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private RectTransform _rectTransform;
        [SerializeField]
        private Image _image;
        [SerializeField]
        private GameObject _recipeBackground;
        [SerializeField]
        private CustomText _amount;

        // PORTED_RVA: 0x517b688
        // PORTED_RVA: 0x517b724
        public event Action PointerUp;

        // PORTED_RVA: 0x517b7c0
        // PORTED_RVA: 0x517b870
        public event Action<Vector3, Vector3> PointerDown;

        // PORTED_RVA: 0x517b920
        public void SetActive(bool isActive)
        {
            _root.SetSafeActive(isActive);
        }

        // PORTED_RVA: 0x517b92c
        public void SetImage(Sprite sprite)
        {
            _image.sprite = sprite;
        }

        // PORTED_RVA: 0x517b944
        public void SetRecipeBackground(bool isActive)
        {
            _recipeBackground.SetSafeActive(isActive);
        }

        // PORTED_RVA: 0x517b950
        public void SetAmount(int amount)
        {
            _amount.SetText(amount > 0 ? amount.ToString() : "");
        }

        // PORTED_RVA: 0x517b9b0
        public void OnPointerDown(PointerEventData eventData)
        {
            if (PointerDown == null)
            {
                return;
            }
            Vector3 position = _rectTransform.position;
            float width = _rectTransform.rect.width;
            PointerDown.Invoke(position, Vector3.right * (width * 0.8f));
        }

        // PORTED_RVA: 0x517bad0
        public void OnPointerUp(PointerEventData eventData)
        {
            PointerUp?.Invoke();
        }

        // PORTED_RVA: 0x517baec
        public FurnitureSpecializationRewardContainer()
        {
        }
    }
}
