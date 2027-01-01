using System;
using System.Collections.Generic;
using static LdoeCustom.Overrides.ReferenceDictHelpers;

namespace LdoeCustom.Overrides
{
    internal static class EconomyTimerOverrides
    {
        public static void Apply(IDictionary<string, object> repositories)
        {
            IDictionary<string, object> dailyLogin = MaterializeSectionShallow(repositories, "daily_login");
            if (dailyLogin != null)
            {
                dailyLogin["additional_global_map_auto_show_dialog_requirement"] = MakeDict("type", "false");
            }

            IDictionary<string, object> rfmOffers = MaterializeSectionShallow(repositories, "rfm_offers");
            if (rfmOffers != null)
            {
                rfmOffers["rfm_available_requirement"] = MakeDict("type", "false");
            }

            Dictionary<string, object> adsActions = MaterializeSection(repositories, "ads_actions");
            if (adsActions != null)
            {
                foreach (object actObj in adsActions.Values)
                {
                    if (actObj is Dictionary<string, object> actDict)
                    {
                        actDict["requirement"] = MakeDict("type", "false");
                    }
                }
            }

            if (repositories.TryGetValue("player", out object pRootObj)
                && pRootObj is Dictionary<string, object> pRoot
                && pRoot.TryGetValue("player", out object pObj)
                && pObj is Dictionary<string, object> pDict
                && pDict.TryGetValue("resources", out object resObj)
                && resObj is Dictionary<string, object> resDict
                && resDict.TryGetValue("temp_coins", out object coinsObj)
                && coinsObj is Dictionary<string, object> coinsDict)
            {
                coinsDict["amount"] = 0L;
            }

            Dictionary<string, object> workbenches = MaterializeSection(repositories, "workbenches");
            if (workbenches != null)
            {
                foreach (object wbObj in workbenches.Values)
                {
                    if (!(wbObj is Dictionary<string, object> wb))
                    {
                        continue;
                    }
                    ScaleTimerTable(wb, "recipes");
                    ScaleTimerTable(wb, "fuel");
                    if (wb.TryGetValue("min_repair_time", out object mrt) && mrt != null && !(mrt is IDictionary<string, object>))
                    {
                        wb["min_repair_time"] = (long)Math.Max(10L, (long)Math.Round(Convert.ToDouble(mrt) * 0.25));
                    }
                    if (wb.TryGetValue("time_to_repair_one_percent_durability", out object trp) && trp != null && !(trp is IDictionary<string, object>))
                    {
                        wb["time_to_repair_one_percent_durability"] = Math.Max(1.0, Convert.ToDouble(trp) * 0.25);
                    }
                    wb["skip_by_coins_possibility"] = false;
                    wb["skip_by_ads_possibility"] = false;
                }
            }

            IDictionary<string, object> amounts = MaterializeSectionShallow(repositories, "amounts");
            if (amounts != null && amounts.ContainsKey("growth_points_speed_amount"))
            {
                amounts["growth_points_speed_amount"] = MakeDict("type", "single", "amount", 4.0);
            }
        }

        private static void ScaleTimerTable(Dictionary<string, object> wb, string key)
        {
            if (!wb.TryGetValue(key, out object obj) || !(obj is Dictionary<string, object> table))
            {
                return;
            }
            List<string> keys = new List<string>(table.Keys);
            for (int i = 0; i < keys.Count; i++)
            {
                string k = keys[i];
                if (table[k] != null && !(table[k] is IDictionary<string, object>))
                {
                    double secs = Convert.ToDouble(table[k]);
                    if (secs > 10.0)
                    {
                        table[k] = (long)Math.Max(10L, (long)Math.Round(secs * 0.25));
                    }
                }
            }
        }
    }
}
