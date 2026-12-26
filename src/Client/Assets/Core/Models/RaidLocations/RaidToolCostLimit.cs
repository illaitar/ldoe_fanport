// PORTED_CLASS: Assets.Core.Models.RaidLocations.RaidToolCostLimit
using Assets.Core.Models.Builder.RaidGraph;

namespace Assets.Core.Models.RaidLocations
{
    public class RaidToolCostLimit
    {
        private readonly string _tool;
        private readonly float _min;
        private readonly float _max;

        // PORTED_RVA: 0x5c4c9c0
        public RaidToolCostLimit(string tool, float min, float max)
        {
            _tool = tool;
            _min = min;
            _max = max;
        }

        // PORTED_RVA: 0x5c4d0c4
        public bool Check(double power, RaidStat stat)
        {
            double stolenAmount = stat.GetStolenAmount(power, _tool);
            return stolenAmount >= _min && stolenAmount <= _max;
        }
    }
}
