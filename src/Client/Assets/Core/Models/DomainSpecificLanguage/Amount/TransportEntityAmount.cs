// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.TransportEntityAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Transport;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class TransportEntityAmount : Amount, ISingleProxyAmount, IAmount, ITyped
    {
        private readonly IAmount _amount;
        private readonly string _transportId;

        public IAmount Amount
        {
            // PORTED_RVA: 0x47ebd58
            get => _amount;
        }

        // PORTED_RVA: 0x47ebd60
        public TransportEntityAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _transportId = descrNode.GetString("transport_id", string.Empty);
            _amount = BuildTyped<IAmount>(descrNode.GetNode("amount"));
        }

        // PORTED_RVA: 0x47ebe50
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return _amount.Generate(entity.Context.Player.Transport.Get<TransportModel>(_transportId), arguments);
        }
    }
}
