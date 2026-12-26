// PORTED_CLASS: Framework.Legacy.Udp.Wrapper.StatisticParameter
namespace Framework.Legacy.Udp.Wrapper
{
    public class StatisticParameter
    {
        private uint _oldValue;
        private uint _current;

        // PORTED_RVA: 0x89094b0
        public uint Value => _oldValue + _current;

        // PORTED_RVA: 0x8909468
        public StatisticParameter()
        {
        }

        // PORTED_RVA: 0x8909490
        public void Update(uint newValue)
        {
            if (newValue < _oldValue)
            {
                _current += _oldValue;
            }

            _oldValue = newValue;
        }
    }
}
