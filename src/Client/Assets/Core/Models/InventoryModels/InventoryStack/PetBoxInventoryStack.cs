// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.PetBoxInventoryStack
using System.Collections.Generic;
using Assets.Core.Any;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class PetBoxInventoryStack : InventoryStack<PetBoxInventoryStackDescription>
    {
        private string _color;
        private int _gender;
        private int _rank;
        private int _maxRank;

        // PORTED_RVA: 0x5d80774
        public string Color => _color;

        // PORTED_RVA: 0x5d8077c
        public int Gender => _gender;

        // PORTED_RVA: 0x5d80784
        public int Rank => _rank;

        // PORTED_RVA: 0x5d8078c
        public int MaxRank => _maxRank;

        // PORTED_RVA: 0x5d80054
        public PetBoxInventoryStack(string id, PetBoxInventoryStackDescription description, IDictionary<string, object> initNode)
            : base(id, description, initNode)
        {
            _color = initNode.GetString("color", "");
            _gender = initNode.GetInt("gender", 0);
            _rank = initNode.GetInt("rank", 0);
            _maxRank = initNode.GetInt("max_rank", 0);
        }

        // PORTED_RVA: 0x5d801cc
        public void SetColor(string color)
        {
            _color = color;
        }

        // PORTED_RVA: 0x5d801d4
        public void SetGender(int gender)
        {
            _gender = gender;
        }

        // PORTED_RVA: 0x5d801dc
        public void SetRank(int rank)
        {
            _rank = rank;
        }

        // PORTED_RVA: 0x5d801e4
        public void SetMaxRank(int maxRank)
        {
            _maxRank = maxRank;
        }

        // PORTED_RVA: 0x5d801ec
        public override bool IsEmpty()
        {
            return false;
        }

        // PORTED_RVA: 0x5d801f4
        public override bool CheckMerge(IInventoryStack stack)
        {
            return false;
        }

        // PORTED_RVA: 0x5d801fc
        protected override IDictionary<string, object> GetCloneRawNode()
        {
            return new Dictionary<string, object>
            {
                ["color"] = _color,
                ["gender"] = _gender,
                ["rank"] = _rank,
                ["max_rank"] = _maxRank
            };
        }

        // PORTED_RVA: 0x5d80380
        public override int GetAmount()
        {
            return 1;
        }

        // PORTED_RVA: 0x5d80388
        public override int DefaultMaxAmount()
        {
            return 1;
        }

        // PORTED_RVA: 0x5d80390
        public override int ChangeAmount(int diff)
        {
            return diff;
        }

        // PORTED_RVA: 0x5d80398
        public override int SetAmount(int amount)
        {
            return 1;
        }

        // PORTED_RVA: 0x5d803a0
        protected override void OnSerialize(ISerializeWriter writer, bool nextValue)
        {
            if (nextValue)
            {
                writer.NextValue();
            }
            writer.WriteKeyValue("color", _color);
            writer.NextValue();
            writer.WriteKeyValue("gender", _gender);
            writer.NextValue();
            writer.WriteKeyValue("rank", _rank);
            writer.NextValue();
            writer.WriteKeyValue("max_rank", _maxRank);
        }
    }
}
