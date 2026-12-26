// PORTED_CLASS: LdoeClient.Models.DelayedResponseValue
using Framework.Legacy.Core.Value;

namespace LdoeClient.Models
{
    public class DelayedResponseValue : IDelayedResponseValue
    {
        private readonly bool _result;
        private readonly IValue _response;

        // PORTED_RVA: 0x8945910
        public bool Result => _result;

        // PORTED_RVA: 0x8945918
        public IValue Response => _response;

        // PORTED_RVA: 0x89458d8
        public DelayedResponseValue(bool result, IValue response)
        {
            _response = response;
            _result = result;
        }
    }
}
