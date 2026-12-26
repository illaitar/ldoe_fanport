// PORTED_CLASS: LdoeClient.Models.Clan.ClanListModel
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Value;

namespace LdoeClient.Models.Clan
{
    public class ClanListModel
    {
        private readonly Dictionary<int, List<ClanItemValue>> _pages = new Dictionary<int, List<ClanItemValue>>();
        private long _index;
        private int _lastPage;

        // PORTED_RVA: 0x89cc3b8
        private bool IsEnd => _index == -1L;

        // PORTED_RVA: 0x89cc420
        public long Index => _index;

        // PORTED_RVA: 0x89cbbcc
        public void ReadPageValue(IValue value, Func<string, string> filterText)
        {
            _index = value[0].AsLong();
            var list = new List<ClanItemValue>();
            foreach (var item in value[1].AsList())
            {
                string name = item[0].AsString();
                string joinType = item[1].AsString();
                list.Add(new ClanItemValue(name, filterText(name), joinType));
            }
            _lastPage++;
            _pages.Add(_lastPage, list);
        }

        // PORTED_RVA: 0x89cc33c
        public List<ClanItemValue> GetPage(int pageNum)
        {
            return _pages[pageNum];
        }

        // PORTED_RVA: 0x89cc394
        public bool IsNeedNextPage(int pageNum)
        {
            return !IsEnd && _lastPage == pageNum;
        }

        // PORTED_RVA: 0x89cc3c8
        public void Clear()
        {
            _index = 0L;
            _lastPage = 0;
            _pages.Clear();
        }

        // PORTED_RVA: 0x89cc428
        public bool IsPrevPageExist(int page)
        {
            return page > 1 && _pages.ContainsKey(page - 1);
        }

        // PORTED_RVA: 0x89cc498
        public bool IsNextPageExist(int page)
        {
            return _pages.ContainsKey(page + 1);
        }

        // PORTED_RVA: 0x89cc4f0
        public ClanListModel()
        {
        }
    }
}
