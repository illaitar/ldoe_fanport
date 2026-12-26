// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.RandomGlobalMapEventDescription
using Extensions;

namespace Assets.Core.Game.GlobalMap.Models.GlobalMapEvent
{
    public sealed class RandomGlobalMapEventDescription : global::Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.GlobalMapEventDescription
    {
        private readonly float _probability;
        private readonly global::Assets.Core.Models.Tuple.CustomTuple<float, float> _timeRange;
        private readonly string _random;

        // PORTED_RVA: 0x484b7c8
        public RandomGlobalMapEventDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _probability = descrNode.GetFloat("probability", 0f);
            global::System.Collections.Generic.List<float> timeRangeList = descrNode.GetFloatList("time_range");
            _timeRange = new global::Assets.Core.Models.Tuple.CustomTuple<float, float>(timeRangeList[0], timeRangeList[1]);
            _random = descrNode.GetString("random", "");
        }

        // PORTED_RVA: 0x484b960
        public override bool Check(global::Assets.Core.Models.Entity.IEntity player)
        {
            if (!base.Check(player))
            {
                return false;
            }
            return GetRange(player, 0f, 1f) <= _probability;
        }

        // PORTED_RVA: 0x484bb48
        public override double CalculateEventTime(global::Assets.Core.Models.Entity.IEntity player, int eventPointId)
        {
            return GetRange(player, _timeRange.Item1, _timeRange.Item2);
        }

        // PORTED_RVA: 0x484b9b0
        private float GetRange(global::Assets.Core.Models.Entity.IEntity entity, float min, float max)
        {
            if (string.IsNullOrEmpty(_random))
            {
                return global::UnityEngine.Random.Range(min, max);
            }
            return entity.Context.Player.RandomModels[_random].FromRange(min, max, true);
        }
    }
}
