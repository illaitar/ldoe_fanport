using Assets.Core.Extensions;
using Assets.Core.Game.UI.State;
using Assets.Core.UI.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Extensions;

namespace Client.UI.Common.RewardCustomStats
{
    public class RewardCustomStatView : ViewBase, IRewardCustomStatView
    {
        [SerializeField]
        private GameObject _root;

        [SerializeField]
        private Image _icon;

        [SerializeField]
        private CustomText _description;

        [SerializeField]
        private CustomText _firstValue;

        [SerializeField]
        private CustomText _secondValue;

        [SerializeField]
        private StateElementBase _rank;

        [SerializeField]
        private StateElementBase _state;

        public void UpdateStatValues(string description, string firstValue, Sprite sprite = null, string secondValue = "", bool showSecondValue = false)
        {
            _root.SetSafeActive(true);
            _description.text = description;
            _firstValue.text = firstValue;
            _secondValue.text = secondValue;
            _state.State = showSecondValue ? 1 : 0;
            bool hasSprite = sprite != null;
            _icon.gameObject.SetSafeActive(hasSprite);
            if (hasSprite)
            {
                _icon.sprite = sprite;
            }
        }

        public void UpdateRankValues(string description, int rankState)
        {
            _root.SetSafeActive(true);
            _icon.gameObject.SetSafeActive(false);
            _description.text = description;
            _state.State = 2;
            _rank.State = rankState + 1;
        }

        public void UpdateWeaponValues(Sprite sprite, string description, string value)
        {
            _root.SetSafeActive(true);
            _icon.sprite = sprite;
            _description.text = description;
            _state.State = 0;
            _firstValue.text = value;
        }

        protected override void OnInit()
        {
        }

        protected override void OnDispose()
        {
        }
    }
}
