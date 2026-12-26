// PORTED_CLASS: Assets.Core.Game.News.NewsDataJsonParser
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using fastJSON;

namespace Assets.Core.Game.News
{
    public class NewsDataJsonParser
    {
        // PORTED_RVA: 0x48761d4
        public static RemoteNewsData Parse(string json)
        {
            IDictionary<string, object> dict = (IDictionary<string, object>)JSON.Parse(json);
            return new RemoteNewsData
            {
                right = GetInfoArray((IList<object>)dict["right"]),
                left = GetInfoArray((IList<object>)dict["left"])
            };
        }

        // PORTED_RVA: 0x4876480
        private static NewsInfo[] GetInfoArray(IList<object> array)
        {
            NewsInfo[] result = new NewsInfo[array.Count];
            for (int i = 0; i < result.Length; i++)
            {
                IDictionary<string, object> item = (IDictionary<string, object>)array[i];
                NewsInfo info = new NewsInfo();
                result[i] = info;
                info.Name = item["name"].ToString();
                if (item.ContainsKey("start_date"))
                {
                    result[i].StartTime = DateTime.Parse(item["start_date"].ToString()).ToUniversalTime();
                }

                if (item.ContainsKey("locales"))
                {
                    IList<object> locales = (IList<object>)item["locales"];
                    result[i].Locales = new List<string>();
                    for (int j = 0; j < locales.Count; j++)
                    {
                        result[i].Locales.Add(locales[j].ToString());
                    }
                }

                if (item["transaction"] != null)
                {
                    result[i].Transaction = item["transaction"].ToString();
                }
            }

            return result;
        }

        // PORTED_RVA: 0x4876cc0
        public NewsDataJsonParser()
        {
        }
    }
}
