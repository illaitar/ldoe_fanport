// PORTED_CLASS: Assets.Core.Models.Ratings.SingleRatings
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.Ratings.Descriptions;
using Extensions;

namespace Assets.Core.Models.Ratings
{
    public class SingleRatings : global::Assets.Core.Models.Entity.Entity
    {
        // PORTED_RVA: 0x5c4a0a4
        public SingleRatings(string id, EntityContext context, IDictionary<string, object> initNode)
            : base(id, context)
        {
            foreach (KeyValuePair<string, SingleRatingVariantsDescription> pair in _context.References.SingleRatings)
            {
                AddProperty(pair.Key, new SingleRating(pair.Key, _context, initNode.TryGetNode(pair.Key)));
            }
        }

        // PORTED_RVA: 0x5c4a298
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            bool needNext = false;
            foreach (KeyValuePair<string, IModel> pair in _properties)
            {
                if (pair.Value.IsSerializable)
                {
                    if (needNext)
                    {
                        writer.NextValue();
                    }
                    writer.WriteKeyValue(pair.Key, pair.Value);
                    needNext = true;
                }
            }
            writer.WriteDictionaryEnd();
        }
    }
}
