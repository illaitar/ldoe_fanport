// PORTED_CLASS: Assets.Core.Game.News.NewsInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;

namespace Assets.Core.Game.News
{
    [Serializable]
    public class NewsInfo
    {
        public string Name;
        public string Transaction;
        public DateTime StartTime;
        public List<string> Locales;

        // PORTED_RVA: 0x4876cb8
        public NewsInfo()
        {
        }
    }
}
