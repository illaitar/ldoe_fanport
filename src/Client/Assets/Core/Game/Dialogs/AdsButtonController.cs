// PORTED_CLASS: Assets.Core.Game.Dialogs.AdsButtonController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews.Ads;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Framework.Legacy.Ecs.Resource;
using UnityEngine.Events;

namespace Assets.Core.Game.Dialogs
{
    public sealed class AdsButtonController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly AdsButtonContainer _container;
        private readonly string _adUnit;
        private readonly IResource _impressionsResource;
        private readonly IRequirementObserver _skipAdsRequirementObserver;
        private int _lastRemainingImpressions = -1;
        private Func<(int remaining, int max), (int remaining, int max)> _impressionsAmountsModifier;

        // PORTED_RVA: 0x4d1e664
        // PORTED_RVA: 0x4d1e95c
        public event UnityAction Clicked
        {
            add => _container.Button.onClick.AddListener(value);
            remove => _container.Button.onClick.RemoveListener(value);
        }

        // PORTED_RVA: 0x4d1e3e0
        public AdsButtonController(GameManager manager, AdsButtonContainer container, string adUnit)
        {
            _manager = manager;
            _container = container;
            _adUnit = adUnit;

            IRequirement skipAdsRequirement = AdsHelper.GetSkipAdsRequirement(_manager.EntityContext, _adUnit);
            _skipAdsRequirementObserver = FactoryManager.Factory.Build<IRequirementObserver>(
                skipAdsRequirement.Type,
                new object[] { _manager.Player, skipAdsRequirement });
            _impressionsResource = AdsHelper.GetImpressionsCountResource(_manager.EntityContext, _adUnit);
            Attach();
        }

        // PORTED_RVA: 0x4d20d90
        protected override void OnActivate()
        {
            UpdateSkipAdsView();
            UpdateImpressionsView();
        }

        // PORTED_RVA: 0x4d1e860
        public void SetVisibility(bool isVisible)
        {
            _container.SetActive(isVisible);
        }

        // PORTED_RVA: 0x4d1e880
        public void SetInteractable(bool isInteractable)
        {
            _container.SetInteractable(isInteractable);
        }

        // PORTED_RVA: 0x4d20f5c
        public void SetIconLabelAmount(int amount)
        {
            _container.SetIconLabelAmount(amount);
        }

        // PORTED_RVA: 0x4d1e690
        public void SetLabelTerm(string term)
        {
            _container.SetLabelTerm(term);
        }

        // PORTED_RVA: 0x4d1e898
        public void SetTimer(bool isVisible, double amount)
        {
            _container.SetTimer(isVisible, amount);
        }

        // PORTED_RVA: 0x4d20ac4
        private void Attach()
        {
            _skipAdsRequirementObserver.Attach();
            _skipAdsRequirementObserver.Changed += OnSkipAdsRequirementChanged;
            _manager.ModelView.SecondsRate.OnTick += OnSecondsRateTick;
            _impressionsResource.AmountChanged += OnResourceAmountChanged;
            _container.Destroyed += OnContainerDestroyed;
        }

        // PORTED_RVA: 0x4d20f70
        private void OnResourceAmountChanged(IResource _, long __, long ___)
        {
            UpdateImpressionsView();
        }

        // PORTED_RVA: 0x4d20f74
        private void OnSecondsRateTick()
        {
            UpdateImpressionsView();
        }

        // PORTED_RVA: 0x4d20f78
        private void OnSkipAdsRequirementChanged(IRequirementObserver observer)
        {
            UpdateSkipAdsView();
        }

        // PORTED_RVA: 0x4d20f7c
        private void OnContainerDestroyed()
        {
            Detach();
        }

        // PORTED_RVA: 0x4d21250
        public void SetImpressionsAmountsModifier(Func<(int remaining, int max), (int remaining, int max)> modifier)
        {
            _impressionsAmountsModifier = modifier;
            _lastRemainingImpressions = -1;
            UpdateImpressionsView();
        }

        // PORTED_RVA: 0x4d20e70
        private void UpdateImpressionsView()
        {
            (int remaining, int max) amounts = _manager.ModelView.AdsModelView.GetRemainingImpressions(_manager.EntityContext, _adUnit);
            if (_impressionsAmountsModifier != null)
            {
                amounts = _impressionsAmountsModifier(amounts);
            }

            if (_lastRemainingImpressions != amounts.remaining)
            {
                _container.SetImpressions(true, amounts.remaining, amounts.max);
                _lastRemainingImpressions = amounts.remaining;
            }
        }

        // PORTED_RVA: 0x4d20da8
        private void UpdateSkipAdsView()
        {
            _container.SetSkipAdsLayout(_skipAdsRequirementObserver.Check());
        }

        // PORTED_RVA: 0x4d20f80
        private void Detach()
        {
            _skipAdsRequirementObserver.Detach();
            _skipAdsRequirementObserver.Changed -= OnSkipAdsRequirementChanged;
            _manager.ModelView.SecondsRate.OnTick -= OnSecondsRateTick;
            _impressionsResource.AmountChanged -= OnResourceAmountChanged;
            _container.Destroyed -= OnContainerDestroyed;
        }

        // PORTED_RVA: 0x4d21274
        protected override void OnDeactivate()
        {
            Detach();
            _impressionsAmountsModifier = null;
        }
    }
}
