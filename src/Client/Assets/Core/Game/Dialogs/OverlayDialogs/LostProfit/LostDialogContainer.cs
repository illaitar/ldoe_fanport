// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.LostProfit.LostDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Assets.Core.Game.UI.State;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.LostProfit
{
    public sealed class LostDialogContainer : MonoBehaviour
    {
        [SerializeField]
        private CustomText _title;

        [SerializeField]
        private RectTransform _freeRewardsRootTransform;

        [SerializeField]
        private ScrollRect _freeRewardsScroll;

        [SerializeField]
        private StateElementBase _freeRewardsState;

        [SerializeField]
        private Button _claimRewardsButton;

        [SerializeField]
        private GameObject _claimRewardsLoading;

        [SerializeField]
        private RectTransform _premiumRewardsRootTransform;

        [SerializeField]
        private ScrollRect _premiumRewardsScroll;

        [SerializeField]
        private StateElementBase _premiumRewardsState;

        [SerializeField]
        private Button _buyPremiumButton;

        [SerializeField]
        private GameObject _vipPointsRoot;

        [SerializeField]
        private CustomText _vipPointsText;

        // PORTED_RVA: 0x4f803d0
        public Transform FreeRewardsRootTransform => _freeRewardsRootTransform;

        // PORTED_RVA: 0x4f803d8
        public Button ClaimRewardsButton => _claimRewardsButton;

        // PORTED_RVA: 0x4f803e0
        public Transform PremiumRewardsRootTransform => _premiumRewardsRootTransform;

        // PORTED_RVA: 0x4f803e8
        public Button BuyPremiumButton => _buyPremiumButton;

        // PORTED_RVA: 0x4f803f0
        public void SetTitle(string term)
        {
            _title.text = LocalizationManager.GetTermTranslation(term, true);
        }

        // PORTED_RVA: 0x4f80494
        public void SetClaimWaitActive(bool active)
        {
            _claimRewardsLoading.SetSafeActive(active);
            _claimRewardsButton.interactable = !active;
        }

        // PORTED_RVA: 0x4f804d4
        public void SetPremiumRewardsScroll(bool hasScroll)
        {
            _premiumRewardsState.State = hasScroll ? 1 : 0;
            _premiumRewardsScroll.enabled = hasScroll;
            _premiumRewardsRootTransform.pivot = new Vector2(hasScroll ? 0f : 0.5f, _premiumRewardsRootTransform.pivot.y);
            Vector3 localPos = _premiumRewardsRootTransform.localPosition;
            _premiumRewardsRootTransform.localPosition = new Vector3(0f, localPos.y, localPos.z);
        }

        // PORTED_RVA: 0x4f8057c
        public void SetFreeRewardsScroll(bool hasScroll)
        {
            _freeRewardsState.State = hasScroll ? 1 : 0;
            _freeRewardsScroll.enabled = hasScroll;
            _freeRewardsRootTransform.pivot = new Vector2(hasScroll ? 0f : 0.5f, _freeRewardsRootTransform.pivot.y);
            Vector3 localPos = _freeRewardsRootTransform.localPosition;
            _freeRewardsRootTransform.localPosition = new Vector3(0f, localPos.y, localPos.z);
        }

        // PORTED_RVA: 0x4f80624
        public void SetVipPoints(int vipPoints)
        {
            _vipPointsRoot.SetSafeActive(vipPoints > 0);
            _vipPointsText.text = vipPoints.ToString();
        }
    }
}
