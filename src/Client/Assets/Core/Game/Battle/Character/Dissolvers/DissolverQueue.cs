// PORTED_CLASS: Assets.Core.Game.Battle.Character.Dissolvers.DissolverQueue
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.Dissolvers
{
    public class DissolverQueue
    {
        private const int StuckQueueThreshold = 32;
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Character.Dissolvers.Intent> _items = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Character.Dissolvers.Intent>();
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Character.Dissolvers.Intent> _itemsCopy = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Character.Dissolvers.Intent>();

        // PORTED_RVA: 0x4bdd180
        public void Enqueue(global::Assets.Core.Game.Battle.Character.Dissolvers.Intent intent)
        {
            _items.Add(intent);
        }

        // PORTED_RVA: 0x4bdd240
        public void Clear()
        {
            _items.Clear();
        }

        // PORTED_RVA: 0x4bdd2b0
        public global::System.ValueTuple<bool, global::Assets.Core.Game.Battle.Character.Dissolvers.DissolverStateMachine.DissolverStateEnum, global::Assets.Core.Game.Battle.Character.Dissolvers.Data.IDissolverStateData> SelectNextState(global::Assets.Core.Game.Battle.Character.Dissolvers.States.DissolverState state)
        {
            if (_items.Count == 0 || (!state.IsCompleted() && !state.IsBreakable()))
            {
                return (false, global::Assets.Core.Game.Battle.Character.Dissolvers.DissolverStateMachine.DissolverStateEnum.None, null);
            }

            global::Assets.Core.Game.Battle.Character.Dissolvers.Intent intent = Dequeue();
            return (true, intent.Data.StateId, intent.Data);
        }

        // PORTED_RVA: 0x4bdd478
        public global::Assets.Core.Game.Battle.Character.Dissolvers.Intent Peek()
        {
            return _items[0];
        }

        // PORTED_RVA: 0x4bdd40c
        private global::Assets.Core.Game.Battle.Character.Dissolvers.Intent Dequeue()
        {
            global::Assets.Core.Game.Battle.Character.Dissolvers.Intent intent = _items[0];
            TruncateAndSwap(1);
            return intent;
        }

        // PORTED_RVA: 0x4bdd4cc
        private void TruncateAndSwap(int startIndex)
        {
            _itemsCopy.Clear();
            for (int i = startIndex; i < _items.Count; i++)
            {
                _itemsCopy.Add(_items[i]);
            }

            global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Character.Dissolvers.Intent> temp = _items;
            _items = _itemsCopy;
            _itemsCopy = temp;
        }

        // PORTED_RVA: 0x4bdd62c
        public DissolverQueue()
        {
        }
    }
}
