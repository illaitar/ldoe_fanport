// PORTED_CLASS: Assets.Core.Models.Builder.RaidGraph.RaidPower
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.Builder.RaidGraph
{
    public class RaidPower
    {
        private readonly global::Assets.Core.Models.Builder.RaidGraph.RaidPowerDescription _description;
        private float _attackPower;
        private float _overAllPower;

        public float AttackPower
        {
            // PORTED_RVA: 0x5ed5068
            get => _attackPower;
        }

        public float OverAllPower
        {
            // PORTED_RVA: 0x5ed5070
            get => _overAllPower;
        }

        // PORTED_RVA: 0x5ecb0ec
        public RaidPower(global::Assets.Core.Models.Builder.RaidGraph.RaidPowerDescription description)
        {
            _description = description;
            ResetPower();
        }

        // PORTED_RVA: 0x5ed504c
        public void ResetPower()
        {
            _attackPower = _description.AttackPower;
            _overAllPower = _description.OverallPower;
        }

        // PORTED_RVA: 0x5ecb1d4
        public bool UseAttackPower(float power)
        {
            if (power <= _attackPower)
            {
                _attackPower -= power;
                _overAllPower -= power;
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x5ecb234
        public bool UseOverAllPower(float power)
        {
            if (power <= _overAllPower)
            {
                _overAllPower -= power;
                if (_overAllPower < _attackPower)
                {
                    _attackPower = _overAllPower;
                }
                return true;
            }
            return false;
        }
    }
}
