// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.Descriptions.ActPremiumWindowDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Shop.Views.Payment;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Game.Dialogs.ActsDialog.Descriptions
{
    public class ActPremiumWindowDescription : Description
    {
        // PORTED_RVA: 0x52e4f0c
        public string Title { get; }

        // PORTED_RVA: 0x52e4f14
        public string Description { get; }

        // PORTED_RVA: 0x52e4f1c
        public ActPremiumImageDescription ImageDescription { get; }

        // PORTED_RVA: 0x52e4f24
        public PaymentDescription PremiumPaymentDescription { get; }

        // PORTED_RVA: 0x52e4f2c
        public string ComingSoonLabel { get; }

        // PORTED_RVA: 0x52e4f34
        public IRequirement ComingSoonActiveRequirement { get; }

        // PORTED_RVA: 0x52e4f3c
        public IRequirement SaleRequirement { get; }

        // PORTED_RVA: 0x52e4f44
        public string SaleLabel { get; }

        // PORTED_RVA: 0x52e49d0
        public ActPremiumWindowDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Title = descrNode.GetString("title", "");
            Description = descrNode.GetString("description", "");
            ImageDescription = new ActPremiumImageDescription(id, descrNode.GetNode("image_description"));
            PremiumPaymentDescription = BuildTypedDescription<PaymentDescription>(descrNode.GetNode("premium_payment"));
            ComingSoonLabel = descrNode.GetString("coming_soon_label", "");
            SaleLabel = descrNode.GetString("sale_label", "");
            IDictionary<string, object> showRewardsNode = descrNode.TryGetNode("show_rewards_label_requirement");
            ComingSoonActiveRequirement = FactoryManager.Factory.Build<IRequirement>(showRewardsNode.GetString("type", "false"), new object[] { showRewardsNode });
            IDictionary<string, object> saleReqNode = descrNode.TryGetNode("sale_requirement");
            SaleRequirement = FactoryManager.Factory.Build<IRequirement>(saleReqNode.GetString("type", "false"), new object[] { saleReqNode });
        }
    }
}
