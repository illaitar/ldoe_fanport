// PORTED_CLASS: Assets.Core.Models.Gifts.Gifts
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;

namespace Assets.Core.Models.Gifts
{
    public class Gifts : IModel, ISerializableObject
    {
        private readonly HashSet<string> _gifts;

        // PORTED_RVA: 0x5dd2538
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5dd2540
        public Gifts(IList<string> giftsNode)
        {
            _gifts = new HashSet<string>(giftsNode);
        }

        // PORTED_RVA: 0x5dd25d0
        public bool Check(IEntity entity, IActionDescription giftDescription)
        {
            return giftDescription.Check(entity, null) && !_gifts.Contains(giftDescription.Id);
        }

        // PORTED_RVA: 0x5dd2738
        public void Make(IEntity entity, IActionDescription giftDescription)
        {
            giftDescription.Make(entity, null);
            _gifts.Add(giftDescription.Id);
        }

        // PORTED_RVA: 0x5dd2888
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteValue(_gifts);
        }
    }
}
