// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.BattlerTransportLevelAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Model.Battler.Transport.Data;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class BattlerTransportLevelAmount : Amount
    {
        private readonly string _transportId;

        // PORTED_RVA: 0x47c91dc
        public BattlerTransportLevelAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _transportId = descrNode.GetString("transport_id", string.Empty);
        }

        // PORTED_RVA: 0x47c9268
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            IEither<IValue, IBattlerTransport> transport = entity.Context.Player.NewMercenaries.Transports.Get(_transportId);
            if (transport.IsLeft)
            {
                return 0.0;
            }
            return transport.AsRight.Grade.Value;
        }
    }
}
