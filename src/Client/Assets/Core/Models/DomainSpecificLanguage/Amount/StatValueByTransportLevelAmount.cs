// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.StatValueByTransportLevelAmount
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Model.Battler.Transport;
using Models.Model.Battler.Transport.Data;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class StatValueByTransportLevelAmount : Amount
    {
        private readonly string _transportId;
        private readonly List<float> _values;

        public IEnumerable<float> Values
        {
            // PORTED_RVA: 0x47e82dc
            get => _values;
        }

        // PORTED_RVA: 0x47e82e4
        public StatValueByTransportLevelAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _transportId = descrNode.GetString("transport_id", string.Empty);
            _values = descrNode.GetFloatList("values");
        }

        // PORTED_RVA: 0x47e83b0
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            IEither<IValue, IBattlerTransport> transport = entity.Context.Player.NewMercenaries.Transports.Get(_transportId);
            if (!BattlerTransportDescription.Enum.Keys.Contains(_transportId))
            {
                return 0.0;
            }

            int grade = transport.IsRight ? transport.AsRight.Grade.Value : 0;
            if (grade >= _values.Count)
            {
                grade = _values.Count - 1;
            }
            return _values[grade];
        }
    }
}
