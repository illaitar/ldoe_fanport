// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.PetInventoryStackBase`1
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Identified;
using Assets.Core.Models.SerializableModels;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public abstract class PetInventoryStackBase<T> : InventoryStack<T>, IPetInventoryStack, IInventoryStack, IIdentified, ITyped, ISerializableObject
        where T : PetInventoryStackDescription
    {
        protected int _gender;
        protected string _name;
        protected string _color;
        protected int _rank;
        protected List<string> _perks;
        protected readonly UidComponent _uid;
        private HashSet<string> _perksHashset;

        // PORTED_RVA: 0x76f8410, 0x76f84c0
        public event Action<IPetInventoryStack, string, string> OnColorChanged;

        // PORTED_RVA: 0x76f8570
        public int Gender => _gender;

        // PORTED_RVA: 0x76f8578
        public string Name => _name;

        // PORTED_RVA: 0x76f8580
        public string Color => _color;

        // PORTED_RVA: 0x76f8588
        public int Rank => _rank;

        // PORTED_RVA: 0x76f8590
        public IEnumerable<string> Perks => _perks;

        // PORTED_RVA: 0x76f8598
        public int PerksCount => _perks.Count;

        // PORTED_RVA: 0x76f85e0
        public int Uid => _uid.Value;

        // PORTED_RVA: 0x76f92e4
        public PetInventoryStackDescription PetDescription => Description;

        // PORTED_RVA: 0x76f85f8
        protected PetInventoryStackBase(string id, T description, IDictionary<string, object> initNode)
            : base(id, description, initNode)
        {
            _gender = initNode.GetInt("gender", 0);
            _name = initNode.GetString("name", "");
            _color = initNode.GetString("color", "");
            _rank = initNode.GetInt("rank", 0);
            _perks = initNode.GetStringList("perks");
            _uid = new UidComponent(initNode);
            _perksHashset = new HashSet<string>(_perks);
        }

        // PORTED_RVA: 0x76f883c
        public void SetGender(int gender)
        {
            _gender = gender;
            CallChanged();
        }

        // PORTED_RVA: 0x76f8850
        public void SetName(string name)
        {
            _name = name;
            CallChanged();
        }

        // PORTED_RVA: 0x76f8884
        public void SetColor(string color)
        {
            string oldColor = _color;
            _color = color;
            CallColorChanged(oldColor, color);
            CallChanged();
        }

        // PORTED_RVA: 0x76f88f4
        private void CallColorChanged(string oldColor, string newColor)
        {
            OnColorChanged?.Invoke(this, oldColor, newColor);
        }

        // PORTED_RVA: 0x76f8920
        public void SetRank(int rank)
        {
            _rank = rank;
            CallChanged();
        }

        // PORTED_RVA: 0x76f8934
        public void AddPerk(string perk)
        {
            if (_perks.Count >= _rank + 1)
            {
                return;
            }
            _perks.Add(perk);
            _perksHashset.Add(perk);
            CallChanged();
        }

        // PORTED_RVA: 0x76f8a50
        public bool ContainsPerk(string perk)
        {
            return _perksHashset.Contains(perk);
        }

        // PORTED_RVA: 0x76f8aa8
        public override bool IsEmpty()
        {
            return false;
        }

        // PORTED_RVA: 0x76f8ab0
        public override bool CheckMerge(IInventoryStack stack)
        {
            return false;
        }

        // PORTED_RVA: 0x76f8ab8
        public override int GetAmount()
        {
            return 1;
        }

        // PORTED_RVA: 0x76f8ac0
        public override int DefaultMaxAmount()
        {
            return 1;
        }

        // PORTED_RVA: 0x76f8ac8
        public override int ChangeAmount(int diff)
        {
            return diff;
        }

        // PORTED_RVA: 0x76f8ad0
        public override int SetAmount(int amount)
        {
            return 1;
        }

        // PORTED_RVA: 0x76f8ad8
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
