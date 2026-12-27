// PORTED_CLASS: Client.Game.Dialogs.Market.RandomItemSequencerDescription
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Randoms;
using Extensions;

namespace Client.Game.Dialogs.Market
{
    public sealed class RandomItemSequencerDescription : ItemSequencerDescriptionBase
    {
        private readonly string _randomId;

        // PORTED_RVA: 0x5127434
        public RandomItemSequencerDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _randomId = descrNode.GetString("random", string.Empty);
        }

        // PORTED_RVA: 0x51274d8
        public override IEnumerable<int> GetIndicesSequence(
            GameManager manager,
            int slotsCount,
            IReadOnlyList<IBlackMarketItemDescription> items,
            HashSet<string> exceededItems)
        {
            IRandomModel randomModel = manager.Player.RandomModels[_randomId];
            List<int> exceededFallbackIndices = new List<int>();
            List<(double, int)> validPool = new List<(double, int)>();

            for (int i = 0; i < items.Count; i++)
            {
                if (exceededItems.Contains(items[i].GetTrackingId(manager)))
                {
                    exceededFallbackIndices.Add(i);
                }
                else
                {
                    validPool.Add((items[i].RandomWeight, i));
                }
            }

            int yielded = 0;
            while (validPool.Count > 0)
            {
                int randomIndex = GetRandomIndexFromItemsPool(randomModel, validPool);
                int itemIndex = validPool[randomIndex].Item2;
                validPool.RemoveAt(randomIndex);
                yielded++;
                yield return itemIndex;
            }

            for (int i = 0; i < exceededFallbackIndices.Count && yielded < slotsCount; i++)
            {
                yielded++;
                yield return exceededFallbackIndices[i];
            }
        }

        // PORTED_RVA: 0x51275e0
        private static int GetRandomIndexFromItemsPool(IRandomModel randomModel, List<(double, int)> items)
        {
            double totalWeight = 0.0;
            for (int i = 0; i < items.Count; i++)
            {
                totalWeight += items[i].Item1;
            }

            float roll = randomModel.FromRange(0f, 1f);
            double acc = 0.0;
            for (int i = 0; i < items.Count; i++)
            {
                acc += items[i].Item1;
                if (acc / totalWeight >= roll)
                {
                    return i;
                }
            }

            return items.Count - 1;
        }
    }
}
