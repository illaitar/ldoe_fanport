// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.PackBuyLimitRequirementObserver
using System;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Shop.Model;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public sealed class PackBuyLimitRequirementObserver : RequirementObserver<PackBuyLimitRequirement>
    {
        private readonly IShopPackModel _packModel;

        // PORTED_RVA: 0x47b9418
        public PackBuyLimitRequirementObserver(IEntity entity, PackBuyLimitRequirement requirement)
            : base(entity, requirement)
        {
            _packModel = _entity.Context.Player.ShopModel.GetPackModel<IPurchasedShopPackModel>(_requirement.PackId);
        }

        // PORTED_RVA: 0x47b9540
        protected override void OnAttach()
        {
            _packModel.Changed += OnPackChanged;
        }

        // PORTED_RVA: 0x47b9630
        protected override void OnDetach()
        {
            _packModel.Changed -= OnPackChanged;
        }

        // PORTED_RVA: 0x47b9724
        private void OnPackChanged(object sender, EventArgs e)
        {
            UpdateCompletedState();
        }
    }
}
