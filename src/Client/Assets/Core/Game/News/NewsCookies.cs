// PORTED_CLASS: Assets.Core.Game.News.NewsCookies
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using System.Linq;
using Utils;

namespace Assets.Core.Game.News
{
    public class NewsCookies
    {
        private List<string> _openedNews;
        private const string _saveKey = "news_cookie";

        // PORTED_RVA: 0x4875ce8
        public void Add(string id)
        {
            if (!_openedNews.Contains(id))
            {
                _openedNews.Add(id);
            }
        }

        // PORTED_RVA: 0x4875dcc
        public void Add(List<string> ids)
        {
            foreach (string id in ids)
            {
                Add(id);
            }
        }

        // PORTED_RVA: 0x4875efc
        public void Save()
        {
            string value = string.Join(" ", _openedNews.ToArray());
            LdoePlayerPrefs.SetString(_saveKey, value);
        }

        // PORTED_RVA: 0x4875fc4
        public void Load()
        {
            _openedNews = LdoePlayerPrefs.GetString(_saveKey, string.Empty).Split(' ').ToList();
        }

        // PORTED_RVA: 0x487608c
        public List<string> GetSortedList()
        {
            _openedNews.Sort();
            return _openedNews;
        }

        // PORTED_RVA: 0x48760e4
        public void Clear()
        {
            LdoePlayerPrefs.DeleteKey(_saveKey);
        }

        // PORTED_RVA: 0x487614c
        public NewsCookies()
        {
            _openedNews = new List<string>();
        }
    }
}
