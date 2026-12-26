// PORTED_CLASS: Assets.Core.Models.Builder.RaidGraph.RaidStat
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Linq;

namespace Assets.Core.Models.Builder.RaidGraph
{
    public class RaidStat
    {
        private readonly global::System.Collections.Generic.List<global::System.Collections.Generic.IDictionary<string, int>> _overallLooted;
        private readonly global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.Building.IGradableBuilding>> _overallWalls;
        private global::System.Collections.Generic.IDictionary<int, global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.Building.IBuilding>> _wallsDamaged;
        private double _overallStolenCost;
        private double _overallPowerSpended;
        private global::System.Collections.Generic.Dictionary<double, global::System.Collections.Generic.Dictionary<string, double>> _stolenByPower;
        private string _currentTool;
        private readonly global::System.Collections.Generic.List<string> _ratingTools;

        public global::System.Collections.Generic.List<global::System.Collections.Generic.IDictionary<string, int>> OverallLooted
        {
            // PORTED_RVA: 0x5ed5a9c
            get => _overallLooted;
        }

        public global::System.Collections.Generic.IDictionary<int, global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.Building.IBuilding>> WallsDamaged
        {
            // PORTED_RVA: 0x5ed5aa4
            get => _wallsDamaged;
        }

        public double OverallStolenCost
        {
            // PORTED_RVA: 0x5ed5aac
            get => _overallStolenCost;
        }

        public double OverallPowerSpended
        {
            // PORTED_RVA: 0x5ed5ab4
            get => _overallPowerSpended;
        }

        public global::System.Collections.Generic.Dictionary<double, global::System.Collections.Generic.Dictionary<string, double>> StolenByPower
        {
            // PORTED_RVA: 0x5ed5abc
            get => _stolenByPower;
        }

        public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.Building.IGradableBuilding>> OverallWalls
        {
            // PORTED_RVA: 0x5ed5ac4
            get => _overallWalls;
        }

        // PORTED_RVA: 0x5ec9d44
        public RaidStat()
        {
            _overallWalls = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.Building.IGradableBuilding>>();
            _stolenByPower = new global::System.Collections.Generic.Dictionary<double, global::System.Collections.Generic.Dictionary<string, double>>();
            _currentTool = "hatchet";
            _ratingTools = new global::System.Collections.Generic.List<string>
            {
                "hatchet",
                "hatchet_iron",
                "c4_explosive"
            };
            _overallLooted = new global::System.Collections.Generic.List<global::System.Collections.Generic.IDictionary<string, int>>();
            _wallsDamaged = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.Building.IBuilding>>();
        }

        // PORTED_RVA: 0x5eca4a0
        public void Clear()
        {
            _overallStolenCost = 0.0;
            _wallsDamaged = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.Building.IBuilding>>();
            _overallPowerSpended = 0.0;
            _overallLooted.Clear();
            _stolenByPower.Clear();
            _stolenByPower[0.0] = new global::System.Collections.Generic.Dictionary<string, double>();
        }

        // PORTED_RVA: 0x5ed5148
        private void AddToolStolen(string tool, double stolen)
        {
            var dict = _stolenByPower[_overallPowerSpended];
            if (dict.ContainsKey(tool))
            {
                dict[tool] = dict[tool] + stolen;
            }
            else
            {
                AddNewTool(tool, stolen);
            }
        }

        // PORTED_RVA: 0x5ed53b0
        private void RemoveToolStolen(string tool, double stolen)
        {
            var dict = _stolenByPower[_overallPowerSpended];
            if (dict.ContainsKey(tool))
            {
                dict[tool] = dict[tool] - stolen;
            }
        }

        // PORTED_RVA: 0x5ed5240
        private void AddNewTool(string tool, double stolen)
        {
            var dict = _stolenByPower[_overallPowerSpended];
            dict[tool] = stolen;
            int idx = _ratingTools.IndexOf(tool);
            while (idx > 0)
            {
                idx--;
                if (dict.TryGetValue(_ratingTools[idx], out double prev))
                {
                    dict[tool] = dict[tool] + prev;
                    return;
                }
            }
        }

        // PORTED_RVA: 0x5ed549c
        public double GetStolenAmount(double power, string tool)
        {
            return GetStolenByPower(power).TryGetValue(tool, out double amount) ? amount : 0.0;
        }

        // PORTED_RVA: 0x5ed5524
        public global::System.Collections.Generic.Dictionary<string, double> GetStolenByPower(double power)
        {
            double selectedKey = 0.0;
            foreach (var kvp in _stolenByPower)
            {
                if (selectedKey < kvp.Key && kvp.Key < power)
                {
                    selectedKey = kvp.Key;
                }
            }
            return _stolenByPower[selectedKey];
        }

        // PORTED_RVA: 0x5ecb1fc
        public void UsedPower(float power, global::System.Collections.Generic.IEnumerable<string> usedTools)
        {
            _overallPowerSpended += power;
            UpdateByPower(_overallPowerSpended);
            UpdateCurrentTool(usedTools);
        }

        // PORTED_RVA: 0x5ed5698
        private void UpdateByPower(double power)
        {
            var last = _stolenByPower.Last();
            _stolenByPower[power] = new global::System.Collections.Generic.Dictionary<string, double>(last.Value);
        }

        // PORTED_RVA: 0x5ed5778
        private void UpdateCurrentTool(global::System.Collections.Generic.IEnumerable<string> usedTools)
        {
            if (usedTools == null)
            {
                return;
            }
            foreach (string tool in usedTools)
            {
                if (_ratingTools.IndexOf(_currentTool) < _ratingTools.IndexOf(tool))
                {
                    _currentTool = tool;
                }
            }
        }

        // PORTED_RVA: 0x5eca5f4
        public void AddOverAllWalls(global::Assets.Core.Models.Users.LocationModel location)
        {
            _overallWalls.Clear();
            foreach (var wall in location.BuilderModel.Walls.Values)
            {
                int gradeIndex = wall.GradeIndex;
                if (!_overallWalls.TryGetValue(gradeIndex, out var list))
                {
                    list = new global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.Building.IGradableBuilding>();
                    _overallWalls[gradeIndex] = list;
                }
                list.Add(wall);
            }
        }

        // PORTED_RVA: 0x5ece564
        public void AddToOverallLooted(global::System.Collections.Generic.IDictionary<string, int> looted)
        {
            _overallLooted.Add(new global::System.Collections.Generic.Dictionary<string, int>(looted));
        }

        // PORTED_RVA: 0x5ed2d44
        public void AddToOverallCost(double value)
        {
            _overallStolenCost += value;
            AddToolStolen(_currentTool, value);
        }

        // PORTED_RVA: 0x5ed5a88
        public void RemoveFromOverallCost(double value)
        {
            _overallStolenCost -= value;
            RemoveToolStolen(_currentTool, value);
        }

        // PORTED_RVA: 0x5ec799c
        public void AddDamagedWall(global::Assets.Core.Models.Builder.Building.IGradableBuilding wall)
        {
            if (!_wallsDamaged.TryGetValue(wall.GradeIndex, out var set))
            {
                set = new global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.Building.IBuilding>();
                _wallsDamaged[wall.GradeIndex] = set;
            }
            set.Add(wall);
        }
    }
}
