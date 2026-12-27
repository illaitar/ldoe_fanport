// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.Premium.PremiumBonusController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Game.Shop.Views.Packs.TrophyRoadPremium;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;

namespace Assets.Core.Game.Dialogs.TrophyRoad.Premium
{
    public class PremiumBonusController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly PremiumBonusContainer _container;
        private PremiumBonusDescription _description;
        private IRequirementObserver _claimRequirementObserver;

        // PORTED_RVA: 0x4e0d940
        // PORTED_RVA: 0x4e0d9dc
        public event Action ClaimRequirementChanged = delegate { };

        // PORTED_RVA: 0x4e0da78
        public PremiumBonusContainer Container => _container;

        // PORTED_RVA: 0x4e0da80
        public PremiumBonusController(GameManager manager, PremiumBonusContainer container, PremiumBonusDescription description)
        {
            _manager = manager;
            _container = container;
            _description = description;
        }

        // PORTED_RVA: 0x4e0dbbc
        protected override void OnActivate()
        {
            SetView(_description);
            Attach();
        }

        // PORTED_RVA: 0x4e0dddc
        public void ReplaceDescription(PremiumBonusDescription newDescription)
        {
            if (_description == newDescription)
            {
                return;
            }

            DetachClaimRequirementObserver();
            AttachClaimRequirementObserver(newDescription);
            SetView(newDescription);
            _description = newDescription;
        }

        // PORTED_RVA: 0x4e0e2a4
        public bool CheckClaimRequirement()
        {
            return _claimRequirementObserver.Check();
        }

        // PORTED_RVA: 0x4e0dbdc
        private void SetView(PremiumBonusDescription description)
        {
            _container.SetIcon(_manager.LoadManager.GetSprite(description.Icon));
            _container.SetName(description.Name.GetLabel(_manager.Player, _manager.EntityContext.Arguments));
            _container.SetClaimState(description.ClaimRequirement.Check(_manager.Player));
        }

        // PORTED_RVA: 0x4e0ddd4
        private void Attach()
        {
            AttachClaimRequirementObserver(_description);
        }

        // PORTED_RVA: 0x4e0df94
        private void AttachClaimRequirementObserver(PremiumBonusDescription description)
        {
            _claimRequirementObserver = FactoryManager.Factory.Build<IRequirementObserver>(description.ClaimRequirement.Type, _manager.Player, description.ClaimRequirement);
            _claimRequirementObserver.Attach();
            _claimRequirementObserver.Changed += OnClaimRequirementChanged;
        }

        // PORTED_RVA: 0x4e0e348
        private void OnClaimRequirementChanged(IRequirementObserver observer)
        {
            _container.SetClaimState(_claimRequirementObserver.Check());
            ClaimRequirementChanged.Invoke();
        }

        // PORTED_RVA: 0x4e0de3c
        private void DetachClaimRequirementObserver()
        {
            _claimRequirementObserver.Changed -= OnClaimRequirementChanged;
            _claimRequirementObserver.Detach();
        }

        // PORTED_RVA: 0x4e0e428
        private void Detach()
        {
            DetachClaimRequirementObserver();
        }

        // PORTED_RVA: 0x4e0e42c
        protected override void OnDeactivate()
        {
            Detach();
        }
    }
}
