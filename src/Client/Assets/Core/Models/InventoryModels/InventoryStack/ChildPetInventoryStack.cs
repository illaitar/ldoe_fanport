// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.ChildPetInventoryStack
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Resources.Description;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class ChildPetInventoryStack : PetInventoryStackBase<ChildPetInventoryStackDescription>
    {
        private readonly List<string> _parentColors;
        private readonly LimitedResource _growthPoints;
        private int _maxRank;

        // PORTED_RVA: 0x5d79c04
        public IEnumerable<string> ParentColors => _parentColors;

        // PORTED_RVA: 0x5d79c0c
        public LimitedResource GrowthPoints => _growthPoints;

        // PORTED_RVA: 0x5d79c14
        public int MaxRank => _maxRank;

        // PORTED_RVA: 0x5d79c1c
        public ChildPetInventoryStack(string id, ChildPetInventoryStackDescription description, IDictionary<string, object> initNode)
            : base(id, description, initNode)
        {
            _parentColors = initNode.GetStringList("parent_colors");
            _growthPoints = new LimitedResource("growth_points", (LimitedResourceDescription)description.GrowthPoints, initNode.TryGetNode("growth_points"), null);
            _maxRank = initNode.GetInt("max_rank", 0);
        }

        // PORTED_RVA: 0x5d79dc4
        public void AddParentColor(string color)
        {
            if (_parentColors.Count == 0 && string.IsNullOrEmpty(_color))
            {
                _color = color;
            }
            _parentColors.Add(color);
        }

        // PORTED_RVA: 0x5d79eb0
        public void SetPerks(IEnumerable<string> perks)
        {
            _perks.Clear();
            foreach (string perk in perks)
            {
                _perks.Add(perk);
            }
        }

        // PORTED_RVA: 0x5d7a1fc
        public void SetMaxRank(int maxRank)
        {
            _maxRank = maxRank;
        }

        // PORTED_RVA: 0x5d7a204
        public bool CheckGrown()
        {
            return _growthPoints.GetAmount() >= _growthPoints.Maximum;
        }

        // PORTED_RVA: 0x5d7a258
        public void Grow(double amount)
        {
            _growthPoints.SetAmount(_growthPoints.GetAmount() + amount);
        }

        // PORTED_RVA: 0x5d7a2d0
        protected override IDictionary<string, object> GetCloneRawNode()
        {
            Dictionary<string, object> growthPointsNode = new Dictionary<string, object>
            {
                ["boost"] = _growthPoints.BoostAmount,
                ["amount"] = _growthPoints.GetAmount()
            };
            return new Dictionary<string, object>
            {
                ["gender"] = _gender,
                ["name"] = _name,
                ["color"] = _color,
                ["rank"] = _rank,
                ["perks"] = new List<object>(_perks),
                ["parent_colors"] = _parentColors,
                ["growth_points"] = growthPointsNode,
                ["max_rank"] = _maxRank,
                ["uid"] = _uid.Value
            };
        }

        // PORTED_RVA: 0x5d7a63c
        protected override void OnSerialize(ISerializeWriter writer, bool nextValue)
        {
            if (nextValue)
            {
                writer.NextValue();
            }
            writer.WriteKeyValue("parent_colors", _parentColors);
            writer.NextValue();
            writer.WriteKeyValue("growth_points", _growthPoints);
            writer.NextValue();
            writer.WriteKeyValue("max_rank", _maxRank);
            writer.NextValue();
            writer.WriteKeyValue("color", _color);
            writer.NextValue();
            writer.WriteKeyValue("gender", _gender);
            writer.NextValue();
            writer.WriteKeyValue("rank", _rank);
            writer.NextValue();
            writer.WriteKeyValue("name", _name);
            if (_perks.Count > 0)
            {
                writer.NextValue();
                writer.WriteKey("perks");
                writer.WriteArrayStart();
                bool hasWritten = false;
                foreach (string perk in _perks)
                {
                    if (hasWritten)
                    {
                        writer.NextValue();
                    }
                    writer.WriteValue(perk);
                    hasWritten = true;
                }
                writer.WriteArrayEnd();
            }
            writer.NextValue();
            writer.WriteValue(_uid);
        }
    }
}
