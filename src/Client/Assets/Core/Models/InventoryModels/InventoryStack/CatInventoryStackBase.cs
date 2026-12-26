// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.CatInventoryStackBase
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Identified;
using Assets.Core.Models.SerializableModels;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public abstract class CatInventoryStackBase : InventoryStack<InventoryStackDescription>, ICatInventoryStack, IInventoryStack, IIdentified, ITyped, ISerializableObject
    {
        protected CatData _data;

        // PORTED_RVA: 0x5d79904
        public CatData Data => _data;

        // PORTED_RVA: 0x5d7990c
        public string Name => _data.Name;

        // PORTED_RVA: 0x5d79924
        public int Gender => _data.Gender;

        // PORTED_RVA: 0x5d7993c
        public int Breed => _data.Breed;

        // PORTED_RVA: 0x5d79954
        public int Color => _data.Color;

        // PORTED_RVA: 0x5d7996c
        public int Experience => _data.Experience;

        // PORTED_RVA: 0x5d79984
        public List<string> Rewards => _data.Rewards;

        // PORTED_RVA: 0x5d78898
        protected CatInventoryStackBase(string id, InventoryStackDescription description, IDictionary<string, object> initNode)
            : base(id, description, initNode)
        {
            _data = new CatData
            {
                Name = initNode.GetString("name", ""),
                Gender = initNode.GetInt("gender", -1),
                Breed = initNode.GetInt("breed", -1),
                Color = initNode.GetInt("color", -1),
                Experience = initNode.GetInt("experience", -1),
                Rewards = initNode.GetStringList("rewards")
            };
        }

        // PORTED_RVA: 0x5d7999c
        public void SetName(string name)
        {
            _data.Name = name;
            CallChanged();
        }

        // PORTED_RVA: 0x5d79a00
        public void SetGender(int gender)
        {
            _data.Gender = gender;
            CallChanged();
        }

        // PORTED_RVA: 0x5d79a5c
        public void SetBreed(int breed)
        {
            _data.Breed = breed;
            CallChanged();
        }

        // PORTED_RVA: 0x5d79ab8
        public void SetColor(int color)
        {
            _data.Color = color;
            CallChanged();
        }

        // PORTED_RVA: 0x5d79b14
        public void SetExperience(int experience)
        {
            _data.Experience = experience;
            CallChanged();
        }

        // PORTED_RVA: 0x5d79b70
        public void SetRewards(List<string> rewards)
        {
            _data.Rewards = rewards;
            CallChanged();
        }

        // PORTED_RVA: 0x5d79bd4
        public override bool IsEmpty()
        {
            return false;
        }

        // PORTED_RVA: 0x5d79bdc
        public override bool CheckMerge(IInventoryStack stack)
        {
            return false;
        }

        // PORTED_RVA: 0x5d79be4
        public override int GetAmount()
        {
            return 1;
        }

        // PORTED_RVA: 0x5d79bec
        public override int DefaultMaxAmount()
        {
            return 1;
        }

        // PORTED_RVA: 0x5d79bf4
        public override int ChangeAmount(int diff)
        {
            return diff;
        }

        // PORTED_RVA: 0x5d79bfc
        public override int SetAmount(int amount)
        {
            return 1;
        }

        // PORTED_RVA: 0x5d78d88
        protected void SerializeCatData(ISerializeWriter writer, bool nextValue)
        {
            if (nextValue)
            {
                writer.NextValue();
            }
            writer.WriteKeyValue("name", _data.Name);
            writer.NextValue();
            writer.WriteKeyValue("gender", _data.Gender);
            writer.NextValue();
            writer.WriteKeyValue("breed", _data.Breed);
            writer.NextValue();
            writer.WriteKeyValue("color", _data.Color);
            writer.NextValue();
            writer.WriteKeyValue("experience", _data.Experience);
            writer.NextValue();
            writer.WriteKey("rewards");
            writer.WriteArrayStart();
            bool isFirst = true;
            foreach (string reward in _data.Rewards)
            {
                if (!isFirst)
                {
                    writer.NextValue();
                }
                writer.WriteValue(reward);
                isFirst = false;
            }
            writer.WriteArrayEnd();
        }

        // PORTED_RVA: 0x5d796a8
        protected Dictionary<string, object> CloneCatDataToRawNode()
        {
            return new Dictionary<string, object>
            {
                ["name"] = _data.Name,
                ["gender"] = _data.Gender,
                ["breed"] = _data.Breed,
                ["color"] = _data.Color,
                ["experience"] = _data.Experience,
                ["rewards"] = new List<object>(_data.Rewards)
            };
        }
    }
}
