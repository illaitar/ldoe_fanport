// PORTED_CLASS: Assets.com.kefir.unity.google_grouping_api.Runtime.FSM.TagsCollection
using System.Collections.Generic;

namespace Assets.com.kefir.unity.google_grouping_api.Runtime.FSM
{
    public class TagsCollection
    {
        private Queue<TagItem> _queue;

        // PORTED_RVA: 0x8c54d08
        public int Count => _queue.Count;

        // PORTED_RVA: 0x8c52740
        public TagsCollection()
        {
            _queue = new Queue<TagItem>();
        }

        // PORTED_RVA: 0x8c53044
        public void Enqueue(string data)
        {
            _queue.Enqueue(new TagItem(data, TagState.Ready));
        }

        // PORTED_RVA: 0x8c54d50
        public TagItem Peek()
        {
            return _queue.Peek();
        }

        // PORTED_RVA: 0x8c54da0
        public TagItem Dequeue()
        {
            return _queue.Dequeue();
        }
    }
}
