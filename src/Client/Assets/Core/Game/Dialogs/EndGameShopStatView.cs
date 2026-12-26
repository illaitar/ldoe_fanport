// PORTED_CLASS: Assets.Core.Game.Dialogs.EndGameShopStatView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Client.UI.Common.RewardCustomStats;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    public sealed class EndGameShopStatView : IRewardCustomStatView
    {
        private const int ValueState = 0;
        private const int TwoValuesState = 1;
        private const int RankState = 2;
        private readonly VisualElement _root;
        private readonly VisualElement _stateHost;
        private readonly VisualElement _icon;
        private readonly Label _description;
        private readonly Label _firstValue;
        private readonly Label _secondValue;

        // PORTED_RVA: 0x4d542a0
        public EndGameShopStatView(VisualElement root)
        {
            _root = root;
            _stateHost = root.Q<VisualElement>(null, "egs-stat") ?? root;
            _icon = root.Q<VisualElement>("egs-stat__icon");
            _description = root.Q<Label>("egs-stat__txt-main");
            _firstValue = root.Q<Label>("egs-stat__txt-stat01");
            _secondValue = root.Q<Label>("egs-stat__txt-stat02");
        }

        // PORTED_RVA: 0x4d5a0a4
        public void UpdateStatValues(string description, string firstValue, Sprite sprite = null, string secondValue = "", bool showSecondValue = false)
        {
            UiToolkitViewUtils.SetDisplayed(_root, true);
            if (_description != null)
            {
                _description.text = description ?? string.Empty;
            }
            if (_firstValue != null)
            {
                _firstValue.text = firstValue ?? string.Empty;
            }
            if (_secondValue != null)
            {
                _secondValue.text = secondValue ?? string.Empty;
            }
            SetState(showSecondValue ? TwoValuesState : ValueState);
            SetIcon(sprite);
        }

        // PORTED_RVA: 0x4d5a370
        public void UpdateRankValues(string description, int rankState)
        {
            UiToolkitViewUtils.SetDisplayed(_root, true);
            SetIcon(null);
            if (_description != null)
            {
                _description.text = description ?? string.Empty;
            }
            SetState(RankState);
            if (_stateHost != null)
            {
                int target = rankState + 1;
                for (int i = 0; i < 5; i++)
                {
                    _stateHost.EnableInClassList("egs-stat--rank-" + i.ToString(), i == target);
                }
            }
        }

        // PORTED_RVA: 0x4d5a428
        public void UpdateWeaponValues(Sprite sprite, string description, string value)
        {
            UiToolkitViewUtils.SetDisplayed(_root, true);
            SetIcon(sprite);
            if (_description != null)
            {
                _description.text = description ?? string.Empty;
            }
            SetState(ValueState);
            if (_firstValue != null)
            {
                _firstValue.text = value ?? string.Empty;
            }
        }

        // PORTED_RVA: 0x4d5a19c
        private void SetState(int state)
        {
            if (_stateHost == null)
            {
                return;
            }
            for (int i = 0; i < 3; i++)
            {
                _stateHost.EnableInClassList("egs-stat--state-" + i.ToString(), i == state);
            }
        }

        // PORTED_RVA: 0x4d5a1f8
        private void SetIcon(Sprite sprite)
        {
            UiToolkitViewUtils.SetDisplayed(_icon, sprite != null);
            if (sprite != null && _icon != null)
            {
                _icon.style.backgroundImage = new StyleBackground(Background.FromSprite(sprite));
            }
        }
    }
}
