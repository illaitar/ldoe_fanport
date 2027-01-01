// PORTED_CLASS: Assets.Core.Game.News.NewsWebViewUtility
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using System.Globalization;
using Assets.Core.Manager;
using Extensions;
using I2.Loc;

namespace Assets.Core.Game.News
{
    public class NewsWebViewUtility
    {
        public const int NeededTotalMemorySizeForNews = 1100;

        // PORTED_RVA: 0x4879b50
        public static string GetFormatDate(GameManager manager)
        {
            return GetDate(manager).ToString("yyyy-MM-ddTHH\\:mm\\:ss.fff");
        }

        // PORTED_RVA: 0x4879f74
        public static DateTime GetDate(GameManager manager)
        {
            double seconds = manager.TsNow != null ? manager.TsNow.Now : DateTime.Now.TotalSeconds();
            return new DateTime(1970, 1, 1, new GregorianCalendar()).AddSeconds(seconds);
        }

        // PORTED_RVA: 0x487977c
        public static string GetHostUrl()
        {
            // LDOE_PATCH: strip remote Kefir news host URL
            return string.Empty;
        }

        // PORTED_RVA: 0x4879be0
        public static string GetLangCode()
        {
            return LocalizationManager.CurrentLanguageCode;
        }

        // PORTED_RVA: 0x487a0fc
        public static string GetFormattedNewsList(List<string> newsList)
        {
            if (newsList.Count > 0)
            {
                return "&new=" + string.Join("_", newsList.ToArray());
            }

            return string.Empty;
        }

        // PORTED_RVA: 0x4879c30
        public static string GetRequest(string langCode, string date, string newsList, string priceList)
        {
            return string.Concat(new string[]
            {
                "?lang=",
                langCode,
                "&date=",
                date,
                newsList,
                priceList
            });
        }

        // PORTED_RVA: 0x487a1d8
        public static string GetNewsNameByNewsPath(string path)
        {
            return path.Replace("/news/", string.Empty).Replace(".json", string.Empty);
        }

        // PORTED_RVA: 0x487a26c
        public NewsWebViewUtility()
        {
        }
    }
}
