// PORTED_CLASS: Assets.Core.Game.News.RemoteNewsData
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Manager;

namespace Assets.Core.Game.News
{
    [Serializable]
    public class RemoteNewsData
    {
        public NewsInfo[] right;
        public NewsInfo[] left;
        private NewsCookies _cookies;

        // PORTED_RVA: 0x487909c
        public List<string> GetNotViewedNews(GameManager manager)
        {
            List<string> names = new List<string>();
            names.AddRange(GetNames(manager, left));
            names.AddRange(GetNames(manager, right));
            _cookies.Load();
            List<string> viewed = _cookies.GetSortedList();
            List<string> notViewed = new List<string>();
            foreach (string name in names)
            {
                string newsName = NewsWebViewUtility.GetNewsNameByNewsPath(name);
                if (viewed.BinarySearch(newsName) < 0)
                {
                    notViewed.Add(newsName);
                }
            }

            return notViewed;
        }

        // PORTED_RVA: 0x487a4ac
        public List<string> GetPacksList()
        {
            List<string> packs = new List<string>();
            packs.AddRange(GetPacks(left));
            packs.AddRange(GetPacks(right));
            return packs;
        }

        // PORTED_RVA: 0x487a56c
        private List<string> GetPacks(NewsInfo[] news)
        {
            List<string> packs = new List<string>();
            for (int i = 0; i < news.Length; i++)
            {
                if (!string.IsNullOrEmpty(news[i].Transaction))
                {
                    packs.Add(news[i].Transaction);
                }
            }

            return packs;
        }

        // PORTED_RVA: 0x487a274
        private List<string> GetNames(GameManager manager, NewsInfo[] news)
        {
            List<string> names = new List<string>();
            DateTime date = NewsWebViewUtility.GetDate(manager);
            for (int i = 0; i < news.Length; i++)
            {
                if ((date - news[i].StartTime).TotalSeconds > 0.0)
                {
                    if (news[i].Locales == null || news[i].Locales.Count == 0 || news[i].Locales.Contains(NewsWebViewUtility.GetLangCode()))
                    {
                        names.Add(news[i].Name);
                    }
                }
            }

            return names;
        }

        // PORTED_RVA: 0x4876418
        public RemoteNewsData()
        {
            _cookies = new NewsCookies();
        }
    }
}
