// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.Premium.TrophyRoadPremiumDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Shop.Controllers.ShopPacks.Dialogs;
using Assets.Core.Game.Shop.Payment;
using Assets.Core.Game.Shop.Views.Packs;
using Assets.Core.Game.Shop.Views.Packs.TrophyRoadPremium;

namespace Assets.Core.Game.Dialogs.TrophyRoad.Premium
{
    public class TrophyRoadPremiumDialog : ShopPackDialogController
    {
        private TrophyRoadPremiumDialogContainer _trophyRoadContainer;
        private PremiumPassController _basePremiumBonusController;
        private PremiumPassController _plusPremiumBonusController;
        private PremiumRewardsController _premiumRewardsController;

        // PORTED_RVA: 0x4e12074
        protected override void OnInit()
        {
            base.OnInit();
            _trophyRoadContainer = (TrophyRoadPremiumDialogContainer)_container;
        }

        // PORTED_RVA: 0x4e12138
        protected override void InitContent()
        {
            base.InitContent();
            ShopPackWithPriceStatesViewDescription viewDescription = (ShopPackWithPriceStatesViewDescription)_shopPackViewDescription;
            PremiumDescription premiumDescription = new PremiumDescription(viewDescription.DialogParams);
            _trophyRoadContainer.SetTitle(premiumDescription.MainTitle);
            CompositePayment compositePayment = (CompositePayment)_payment;
            _basePremiumBonusController = new PremiumPassController(_manager, _trophyRoadContainer.BasePremiumBonusesContainer, premiumDescription.BasePremiumDescription, compositePayment.Payments[0], _shopPackViewDescription);
            _basePremiumBonusController.Activate();
            _plusPremiumBonusController = new PremiumPassController(_manager, _trophyRoadContainer.PlusPremiumBonusesContainer, premiumDescription.PlusPremiumDescription, compositePayment.Payments[1], _shopPackViewDescription);
            _plusPremiumBonusController.Activate();
            InitPremiumRewards(premiumDescription);
            UpdatePremiumLayout();
            Attach();
        }

        // PORTED_RVA: 0x4e124ec
        private void InitPremiumRewards(PremiumDescription premiumDescription)
        {
            if (_premiumRewardsController == null)
            {
                _premiumRewardsController = new PremiumRewardsController(_manager, _trophyRoadContainer.PremiumRewardsContainer, premiumDescription);
                _premiumRewardsController.Activate();
            }
            else
            {
                _premiumRewardsController.Refresh();
            }
        }

        // PORTED_RVA: 0x4e12794
        protected override void OnUpdate()
        {
            base.OnUpdate();
            if (!IsInited)
            {
                return;
            }

            _basePremiumBonusController.Update();
            _plusPremiumBonusController.Update();
        }

        // PORTED_RVA: 0x4e127d4
        protected override void OnHide()
        {
            base.OnHide();
            _basePremiumBonusController?.HidePreview();
            _plusPremiumBonusController?.HidePreview();
        }

        // PORTED_RVA: 0x4e1281c
        protected override void OnNativeReturn()
        {
            if (IsShow)
            {
                Hide();
            }
        }

        // PORTED_RVA: 0x4e12678
        private void Attach()
        {
            _basePremiumBonusController.PaymentComplete += OnComplete;
            _plusPremiumBonusController.PaymentComplete += OnComplete;
            _manager.ModelView.SecondsRate.OnTick += OnSecondsRateTick;
        }

        // PORTED_RVA: 0x4e12824
        private void OnSecondsRateTick()
        {
            UpdatePremiumLayout();
        }

        // PORTED_RVA: 0x4e125a8
        private void UpdatePremiumLayout()
        {
            var (isPremium, isPremiumPlus, _) = _manager.Player.TrophyRoad.GetPremiumInfo();
            _trophyRoadContainer.SetPremiumLayoutState(isPremium, isPremiumPlus);
        }

        // PORTED_RVA: 0x4e128a8
        private void Detach()
        {
            _basePremiumBonusController.PaymentComplete -= OnComplete;
            _plusPremiumBonusController.PaymentComplete -= OnComplete;
            _manager.ModelView.SecondsRate.OnTick -= OnSecondsRateTick;
        }

        // PORTED_RVA: 0x4e129c4
        protected override void OnDispose()
        {
            Detach();
            _basePremiumBonusController?.Deactivate();
            _plusPremiumBonusController?.Deactivate();
            _premiumRewardsController?.Deactivate();
            base.OnDispose();
        }

        // PORTED_RVA: 0x4e12a10
        public TrophyRoadPremiumDialog()
        {
        }
    }
}
