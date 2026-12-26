// PORTED_CLASS: Assets.Core.Models.Ratings.SingleRatingMember
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Randoms;
using Assets.Core.Models.Ratings.Descriptions;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Ratings
{
    public class SingleRatingMember : global::Assets.Core.Models.Entity.Entity
    {
        private readonly IRandomModel _randomModel;

        public string Name { get; private set; }
        public int CurveIndex { get; private set; }
        public float Percent { get; private set; }

        // PORTED_RVA: 0x5c495bc
        public SingleRatingMember(string id, EntityContext context, IDictionary<string, object> initNode)
            : base(id, context)
        {
            Name = initNode.GetString("name", "");
            CurveIndex = initNode.GetInt("curve_index", 0);
            Percent = initNode.GetInt("percent", 0);
            _randomModel = _context.Player.RandomModels["single_rating"];
        }

        // PORTED_RVA: 0x5c4972c
        public void Generate(SingleRatingDescription variant, List<int> nameIndexes, int index)
        {
            int randomIndex = _randomModel.FromRange(0, nameIndexes.Count);
            Name = _context.References.Names[nameIndexes[randomIndex]].TrimEnd();
            nameIndexes.RemoveAt(randomIndex);
            CurveIndex = _randomModel.FromRange(0, variant.CurveIds.Count);
            float percent = variant.Percents[index];
            if (percent < 100f)
            {
                percent += _randomModel.FromRange(-2f, 3f);
            }
            Percent = Mathf.Clamp(percent, 0f, 100f);
        }

        // PORTED_RVA: 0x5c49a54
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("name", Name);
            writer.NextValue();
            writer.WriteKeyValue("curve_index", CurveIndex);
            writer.NextValue();
            writer.WriteKeyValue("percent", Percent);
            writer.WriteDictionaryEnd();
        }
    }
}
