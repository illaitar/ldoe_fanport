using System;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using UnityEngine;
using UnityEngine.UI;

namespace Client.UI.Common.QuestView
{
    public class BestiaryQuestView : QuestView
    {
        [SerializeField]
        private Button _button;

        [Space]
        [SerializeField]
        private Button _pinButton;

        [SerializeField]
        private StateElementBase _pinState;

        [SerializeField]
        private UIElementObject _uiElementObject;

        public event Action RewardClicked;
        public event Action PinClicked;

        protected override void OnInit()
        {
            _pinButton.onClick.AddListener(OnSetPinned);
            _button.onClick.AddListener(OnRewardClick);
        }

        protected override void OnDispose()
        {
            _pinButton.onClick.RemoveListener(OnSetPinned);
            _button.onClick.RemoveListener(OnRewardClick);
        }

        public void SetUIId(string questId)
        {
            _uiElementObject.ChangeUIId(questId);
        }

        public void SetPinned(bool isPinned)
        {
            _pinState.State = isPinned ? 1 : 0;
        }

        private void OnSetPinned()
        {
            PinClicked?.Invoke();
        }

        private void OnRewardClick()
        {
            RewardClicked?.Invoke();
        }
    }
}
