// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.RfmOfferButtonController
using System.Collections.Generic;
using Assets.Core.Game.Shop.Views.Packs;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Content;
using Assets.Core.Models.Rfm;
using Assets.Core.Models.Users;
using Extensions;
using Utils;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class RfmOfferButtonController : UiPushButtonController
    {
        private Player _player;
        private RfmOfferModel _rfmOffer;
        private bool _hasActiveOffer;
        private bool _workCheck = true;
        private RfmOfferButtonContainer _containerPrepared;
        private const string _rfmNewOfferAnimationNeedShow = "rfm_new_offer_animation_need_show";

        // PORTED_RVA: 0x4d08a44
        public override string KeyId => "rfm_offer_button";

        // PORTED_RVA: 0x4d08a84
        protected override void OnInit()
        {
            if (Manager.References.ContentViews.TryGetValue("global_map_rfm_offer_button", out ContentView contentView))
            {
                string reqId = contentView.ParamsNode.GetString("work_requirement", string.Empty);
                _workCheck = Manager.References.Requirements[reqId].Requirement.Check(Manager.Player);
            }

            _player = Manager.Player;
            _rfmOffer = _player.RfmOffer;
            _containerPrepared = Container as RfmOfferButtonContainer;
            UpdateByOffer();

            if (!_workCheck)
            {
                return;
            }

            Manager.ModelView.SecondsRate.OnTick += OnTick;
            _rfmOffer.Changed += OnRfmModelChanged;
            _rfmOffer.NewOffer += OnNewRfmOffer;
        }

        // PORTED_RVA: 0x4d09234
        private void OnTick()
        {
            if (_hasActiveOffer)
            {
                UpdateByOffer();
            }
        }

        // PORTED_RVA: 0x4d09244
        private void OnRfmModelChanged()
        {
            UpdateByOffer();
        }

        // PORTED_RVA: 0x4d09248
        private void OnNewRfmOffer()
        {
            _containerPrepared.UpdateAnimationState(1);
            LdoePlayerPrefs.SetInt(_rfmNewOfferAnimationNeedShow, 1);
        }

        // PORTED_RVA: 0x4d08e9c
        private void UpdateByOffer()
        {
            _hasActiveOffer = _workCheck && _rfmOffer.FirstActiveOffer.HasValue;
            Container.Root.SetSafeActive(_hasActiveOffer);
            bool needShowAnim = LdoePlayerPrefs.GetInt(_rfmNewOfferAnimationNeedShow, 0) == 1;
            _containerPrepared.UpdateAnimationState(needShowAnim ? 1 : 0);

            if (!_hasActiveOffer)
            {
                return;
            }

            IReadOnlyCollection<string> activeOffers = _rfmOffer.ActiveOffers;
            _containerPrepared.UpdateNotifyGO(activeOffers.Count > 1);
            _containerPrepared.SetCount(activeOffers.Count);

            double closestExpiringTs = _rfmOffer.GetClosestExpiringTs();
            if (closestExpiringTs <= 0d)
            {
                if (Container.ButtonText.text != string.Empty)
                {
                    Container.ButtonText.text = string.Empty;
                }
            }
            else
            {
                double secondsLeft = closestExpiringTs - Manager.TsNow.Now;
                if (secondsLeft > 0d)
                {
                    UpdateTimerWarningView(secondsLeft);
                    Container.ButtonText.text = secondsLeft <= 86400d
                        ? TextHelper.ParsTimeDigits(secondsLeft)
                        : TextHelper.ParsTime(secondsLeft);
                }
            }
        }

        // PORTED_RVA: 0x4d092dc
        private void UpdateTimerWarningView(double secondsLeft)
        {
            if (_containerPrepared == null || _containerPrepared.TimerStateImage == null)
            {
                return;
            }

            int warningState = secondsLeft <= _rfmOffer.TimerWarningPeriod ? 1 : 0;
            if (_containerPrepared.TimerStateImage.State != warningState)
            {
                _containerPrepared.TimerStateImage.ApplyStateToTarget(warningState);
            }
        }

        // PORTED_RVA: 0x4d093ec
        protected override void StateDeactivated()
        {
            var firstActiveOffer = _rfmOffer.FirstActiveOffer;
            if (!firstActiveOffer.HasValue)
            {
                return;
            }

            _rfmOffer.UpdateOffers(RfmOpenType.ImmediateDontShowRecent);

            if (!Manager.References.RfmOffers.Offers.TryGetValue(firstActiveOffer.Value.Item1, out RfmOfferDescription offerDescription))
            {
                UpdateByOffer();
                return;
            }

            ShopPackViewDescriptionBase packDescription = offerDescription.GetPackDescription<ShopPackViewDescriptionBase>();
            if (packDescription == null)
            {
                return;
            }

            string dialogId = Manager.References.ContentViews["rfm_offers_pack_openers"].ParamsNode.GetString(packDescription.DialogType, string.Empty);
            var param = new Dictionary<string, object>
            {
                { "pack", packDescription },
                { "rfm_offer_id", offerDescription.Id },
                { "is_rfm", true }
            };
            Manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams(dialogId, param));
            LdoePlayerPrefs.SetInt(_rfmNewOfferAnimationNeedShow, 0);
            UpdateByOffer();
        }

        // PORTED_RVA: 0x4d0975c
        protected override void OnDispose()
        {
            _rfmOffer.Changed -= OnRfmModelChanged;
            _rfmOffer.NewOffer -= OnNewRfmOffer;
            Manager.ModelView.SecondsRate.OnTick -= OnTick;
        }

        // PORTED_RVA: 0x4d0988c
        public RfmOfferButtonController()
        {
        }
    }
}
