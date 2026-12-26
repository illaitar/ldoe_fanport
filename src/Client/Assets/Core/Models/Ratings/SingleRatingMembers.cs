// PORTED_CLASS: Assets.Core.Models.Ratings.SingleRatingMembers
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Ratings.Descriptions;
using Extensions;

namespace Assets.Core.Models.Ratings
{
    public class SingleRatingMembers : global::Assets.Core.Models.Entity.Entity
    {
        public List<SingleRatingMember> Items { get; private set; }

        // PORTED_RVA: 0x5c481ac
        public SingleRatingMembers(string id, EntityContext context, IDictionary<string, object> initNode)
            : base(id, context)
        {
            Items = new List<SingleRatingMember>(initNode.Count);
            foreach (KeyValuePair<string, object> pair in initNode)
            {
                Items.Add(new SingleRatingMember(pair.Key, _context, (IDictionary<string, object>)pair.Value));
            }
        }

        // PORTED_RVA: 0x5c48c94
        public void Generate(SingleRatingDescription variant)
        {
            List<int> nameIndexes = new List<int>(_context.References.Names.Count);
            for (int i = 0; i < _context.References.Names.Count; i++)
            {
                nameIndexes.Add(i);
            }
            Items = new List<SingleRatingMember>(variant.Percents.Count);
            for (int i = 0; i < variant.Percents.Count; i++)
            {
                SingleRatingMember member = new SingleRatingMember(i.ToString(), _context, EmptyRaw.Default);
                member.Generate(variant, nameIndexes, i);
                Items.Add(member);
            }
        }

        // PORTED_RVA: 0x5c49db4
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            bool needNext = false;
            foreach (SingleRatingMember member in Items)
            {
                if (needNext)
                {
                    writer.NextValue();
                }
                writer.WriteKeyValue(member.Id, member);
                needNext = true;
            }
            writer.WriteDictionaryEnd();
        }
    }
}
