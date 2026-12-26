// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.PlayerCollectionProgressAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class PlayerCollectionProgressAmount : Amount
    {
        private readonly IDictionary<string, int> _itemsWeights;

        public string CollectionId
        {
            // PORTED_RVA: 0x47de2dc
            get;
        }

        // PORTED_RVA: 0x47de2e4
        public PlayerCollectionProgressAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            CollectionId = descrNode.GetString("collection_id", string.Empty);
            _itemsWeights = descrNode.GetDictionaryStringInt("items_weights");
        }

        // PORTED_RVA: 0x47de3b0
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            IBuildingCollection collection = entity.Context.Player.Collections.Get<IBuildingCollection>(CollectionId);
            if (collection == null)
            {
                return 0.0;
            }

            int current = 0;
            int total = 0;
            foreach (KeyValuePair<string, IntPrivate> pair in collection.Amounts)
            {
                int weight = _itemsWeights.ContainsKey(pair.Key) ? _itemsWeights[pair.Key] : 1;
                current += pair.Value.GetValue() * weight;
                total += collection.Description.Collections[pair.Key].GetValue() * weight;
            }

            if (total == 0 || current <= 0)
            {
                return 0.0;
            }
            return current >= total ? 1.0 : (double)current / total;
        }
    }
}
