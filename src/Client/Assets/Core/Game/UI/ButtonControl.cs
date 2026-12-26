// PORTED_CLASS: Assets.Core.Game.UI.ButtonControl
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.UI
{
    public class ButtonControl : GraphicStateControl, ISelectable, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler, ISelectHandler, IDeselectHandler
    {
        [SerializeField]
        private bool _interactable = true;
        [Space]
        [SerializeField]
        private Animation _animation;
        [SerializeField]
        private string _downAnimationKey;
        [SerializeField]
        private string _upAnimationKey;

        // PORTED_RVA: 0x47fb488
        // PORTED_RVA: 0x47fb524
        public event Action Click;

        // PORTED_RVA: 0x47fb5c0
        // PORTED_RVA: 0x47fb65c
        public event Action Down;

        // PORTED_RVA: 0x47fb6f8
        // PORTED_RVA: 0x47fb794
        public event Action Up;

        // PORTED_RVA: 0x47fb830
        // PORTED_RVA: 0x47fb8cc
        public event Action Select;

        // PORTED_RVA: 0x47fb968
        // PORTED_RVA: 0x47fba04
        public event Action Deselect;

        // PORTED_RVA: 0x47fb478
        // PORTED_RVA: 0x47fb480
        public bool Interactable
        {
            get => _interactable;
            set => _interactable = value;
        }

        // PORTED_RVA: 0x47fbaa0
        void IPointerClickHandler.OnPointerClick(PointerEventData eventData)
        {
            if (_interactable)
            {
                Click?.Invoke();
            }
        }

        // PORTED_RVA: 0x47fbac4
        void IPointerDownHandler.OnPointerDown(PointerEventData eventData)
        {
            if (_interactable)
            {
                PlayAnimation(_downAnimationKey);
                EventSystem.current.SetSelectedGameObject(gameObject, eventData);
                Down?.Invoke();
            }
        }

        // PORTED_RVA: 0x47fbc7c
        void IPointerUpHandler.OnPointerUp(PointerEventData eventData)
        {
            if (_interactable)
            {
                PlayAnimation(_upAnimationKey);
                Up?.Invoke();
            }
        }

        // PORTED_RVA: 0x47fbcb8
        void ISelectHandler.OnSelect(BaseEventData eventData)
        {
            Select?.Invoke();
        }

        // PORTED_RVA: 0x47fbcd4
        void IDeselectHandler.OnDeselect(BaseEventData eventData)
        {
            Deselect?.Invoke();
        }

        // PORTED_RVA: 0x47fbb80
        private void PlayAnimation(string animationKey)
        {
            if (_animation == null || _animation[animationKey] == null)
            {
                return;
            }

            _animation.Stop();
            _animation.clip = _animation[animationKey].clip;
            _animation.Play();
        }

        // PORTED_RVA: 0x47fbcf0
        public ButtonControl()
        {
        }
    }
}
