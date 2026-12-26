// PORTED_CLASS: Assets.Core.Models.Ratings.SingleRating
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Randoms;
using Assets.Core.Models.Ratings.Descriptions;
using Extensions;

namespace Assets.Core.Models.Ratings
{
    public class SingleRating : global::Assets.Core.Models.Entity.Entity
    {
        private double _startTs;
        private readonly IRandomModel _randomModel;
        private readonly SingleRatingVariantsDescription _description;

        public double EndTs { get; private set; }
        public string VariantId { get; private set; }
        public SingleRatingMembers Members { get; }

        // PORTED_RVA: 0x5c47f1c
        public SingleRatingDescription Description
        {
            get
            {
                _description.Variants.TryGetValue(VariantId, out SingleRatingDescription description);
                return description;
            }
        }

        // PORTED_RVA: 0x5c47f88
        public SingleRating(string id, EntityContext context, IDictionary<string, object> initNode)
            : base(id, context)
        {
            _description = _context.References.SingleRatings[Id];
            _randomModel = _context.Player.RandomModels["single_rating"];
            VariantId = initNode.GetString("variant_id", "");
            _startTs = initNode.GetDouble("start_ts", 0.0);
            EndTs = initNode.GetDouble("end_ts", 0.0);
            Members = new SingleRatingMembers("members", _context, initNode.TryGetNode("members"));
        }

        // PORTED_RVA: 0x5c48654
        public void Start(double endTs)
        {
            EndTs = endTs;
            _startTs = _context.TsNow.Now;
            Dictionary<string, int> weights = new Dictionary<string, int>();
            int totalWeight = 1;
            foreach (KeyValuePair<string, IAmount> pair in _description.Weights)
            {
                if (_description.Variants[pair.Key].Requirement.Check(_context.Player))
                {
                    int weight = (int)_description.Weights[pair.Key].Generate(_context.Player);
                    totalWeight += weight;
                    weights.Add(pair.Key, weight);
                }
            }

            int roll = _randomModel.FromRange(0, totalWeight);
            foreach (KeyValuePair<string, int> pair in weights)
            {
                if (roll <= pair.Value)
                {
                    VariantId = pair.Key;
                    break;
                }
            }

            Members.Generate(_description.Variants[VariantId]);
            MarkChanged();
        }

        // PORTED_RVA: 0x5c4909c
        public float GetProgress()
        {
            return (float)((_context.TsNow.Now - _startTs) / (EndTs - _startTs));
        }

        // PORTED_RVA: 0x5c48fd4
        private void MarkChanged()
        {
            CryptoManager.LastChangeTs++;
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5c49160
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("variant_id", VariantId);
            writer.NextValue();
            writer.WriteKeyValue("start_ts", _startTs);
            writer.NextValue();
            writer.WriteKeyValue("end_ts", EndTs);
            writer.NextValue();
            writer.WriteKeyValue("members", Members);
            writer.WriteDictionaryEnd();
        }
    }
}
