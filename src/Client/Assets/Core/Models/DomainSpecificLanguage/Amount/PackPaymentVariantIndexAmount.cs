// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.PackPaymentVariantIndexAmount
using System;
using System.Collections.Generic;
using Assets.Core.Game.Shop.Views.Packs;
using Assets.Core.Game.Shop.Views.Payment;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Shop.Model;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class PackPaymentVariantIndexAmount : Amount
    {
        private const int NotPinnedIndex = -1;
        private readonly string _packId;
        private readonly PackPaymentType _slot;

        // PORTED_RVA: 0x47dc114
        public PackPaymentVariantIndexAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _packId = descrNode.GetString("pack_id", string.Empty);
            string slot = descrNode.GetString("slot", string.Empty);
            if (string.IsNullOrEmpty(slot))
            {
                _slot = (PackPaymentType)2;
            }
            else if (!Enum.TryParse(slot, true, out _slot) || !Enum.IsDefined(typeof(PackPaymentType), _slot))
            {
                _slot = 0;
            }
        }

        // PORTED_RVA: 0x47dc2d4
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            IShopPackModel packModel = entity.Context.Player.ShopModel.GetPackModel<IShopPackModel>(_packId);
            if (packModel != null
                && packModel.Description is ShopPackViewDescription viewDescription
                && viewDescription.Payments.TryGetValue(_slot, out PaymentDescription paymentDescription)
                && paymentDescription is ConditionalPaymentDescription conditionalPayment
                && conditionalPayment.TryGetStoredVariantIndex(packModel, out int index))
            {
                return index;
            }
            return NotPinnedIndex;
        }
    }
}
