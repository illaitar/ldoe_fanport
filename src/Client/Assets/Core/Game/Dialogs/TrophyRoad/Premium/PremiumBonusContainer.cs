// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.Premium.PremiumBonusContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.TrophyRoad.Premium
{
    public class PremiumBonusContainer : MonoBehaviour
    {
        private enum ClaimedState
        {
            Without = 0,
            With = 1,
        }

        [SerializeField]
        private Image _icon;
        [SerializeField]
        private CustomText _description;
        [SerializeField]
        private StateElementBase _claimState;
        [SerializeField]
        private RectTransform _placeholder;

        // PORTED_RVA: 0x4e0d848
        public void SetIcon(Sprite sprite)
        {
            _icon.sprite = sprite;
        }

        // PORTED_RVA: 0x4e0d860
        public void SetName(string term)
        {
            _description.text = LocalizationManager.GetTermTranslation(term);
        }

        // PORTED_RVA: 0x4e0d904
        public void SetClaimState(bool isClaimed)
        {
            _claimState.State = (int)(isClaimed ? ClaimedState.With : ClaimedState.Without);
        }

        // PORTED_RVA: 0x4e0d924
        public void SetLeftPadding(float padding)
        {
            if (_placeholder != null)
            {
                _placeholder.SetLeft(padding);
            }
        }

        // PORTED_RVA: 0x4e0d938
        public PremiumBonusContainer()
        {
        }
    }
}
