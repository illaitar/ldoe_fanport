// PORTED_CLASS: Assets.Core.Models.RaidLocations.RaidLocationsCategoryCriterionDescription
using System.Collections.Generic;
using Assets.Core.Models.Builder.RaidGraph;
using Extensions;

namespace Assets.Core.Models.RaidLocations
{
    public class RaidLocationsCategoryCriterionDescription : global::Assets.Core.Models.Description.Description
    {
        private readonly double _power;
        private readonly List<RaidToolCostLimit> _costLimits;
        private readonly List<RaidRequiredDamagedWall> _requiredDamagedWalls;
        private readonly List<RequiredWallGrades> _requiredWalls;
        private readonly bool _hasLimits;

        // PORTED_RVA: 0x5c4bcd0
        public RaidLocationsCategoryCriterionDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            _power = descrNode.GetDouble("power", 0.0);
            _costLimits = new List<RaidToolCostLimit>();
            foreach (KeyValuePair<string, object> pair in descrNode.TryGetNode("cost_limits"))
            {
                IList<object> list = (IList<object>)pair.Value;
                float min = float.Parse(list[0].ToString());
                float max = float.Parse(list[1].ToString());
                _costLimits.Add(new RaidToolCostLimit(pair.Key, min, max));
            }

            _requiredDamagedWalls = new List<RaidRequiredDamagedWall>();
            foreach (KeyValuePair<string, object> pair in descrNode.TryGetNode("required_damaged_walls"))
            {
                int gradeIndex = int.Parse(pair.Key);
                int amount = int.Parse(pair.Value.ToString());
                _requiredDamagedWalls.Add(new RaidRequiredDamagedWall(gradeIndex, amount));
            }

            _requiredWalls = new List<RequiredWallGrades>();
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("required_walls"))
            {
                _requiredWalls.Add(new RequiredWallGrades(node));
            }

            _hasLimits = _costLimits.Count > 0;
        }

        // PORTED_RVA: 0x5c4cb04
        public bool CheckRaidStat(RaidStat stat)
        {
            if (!_hasLimits)
            {
                return false;
            }
            foreach (RaidRequiredDamagedWall requiredDamagedWall in _requiredDamagedWalls)
            {
                if (!requiredDamagedWall.Check(stat))
                {
                    return false;
                }
            }
            foreach (RequiredWallGrades requiredWall in _requiredWalls)
            {
                if (!requiredWall.Check(stat))
                {
                    return false;
                }
            }
            foreach (RaidToolCostLimit costLimit in _costLimits)
            {
                if (!costLimit.Check(_power, stat))
                {
                    return false;
                }
            }
            return true;
        }
    }
}
