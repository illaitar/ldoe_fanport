// PORTED_CLASS: Assets.Core.Manager.DeepLinksCollection
using System;
using System.Collections.Generic;
using System.Linq;

namespace Assets.Core.Manager
{
    public class DeepLinksCollection
    {
        private Dictionary<string, DeepLinkRecord> _items = new Dictionary<string, DeepLinkRecord>();

        // PORTED_RVA: 0x578cc48
        // PORTED_RVA: 0x578d340
        public int Count => _items.Count(entry => !entry.Value.Commited);

        // PORTED_RVA: 0x578ce30
        public DeepLinksCollection()
        {
        }

        // PORTED_RVA: 0x578cba4
        public void Add(string id)
        {
            _items[id] = new DeepLinkRecord(id);
        }

        // PORTED_RVA: 0x578cef4
        // PORTED_RVA: 0x578d38c
        // PORTED_RVA: 0x578d3c8
        public IEnumerable<DeepLinkRecord> GetDeepLinksToInvoke()
        {
            return _items.Select(item => item.Value).Where(item => !item.Commited);
        }

        // PORTED_RVA: 0x578c608
        public void Clear()
        {
            _items.Clear();
        }

        // PORTED_RVA: 0x578d0b0
        public (bool, string) Find(Func<DeepLinkRecord, bool> func)
        {
            foreach (KeyValuePair<string, DeepLinkRecord> pair in _items)
            {
                pair.Deconstruct(out _, out DeepLinkRecord record);
                if (func(record))
                {
                    return (true, record.Id);
                }
            }

            return (false, string.Empty);
        }
    }
}
