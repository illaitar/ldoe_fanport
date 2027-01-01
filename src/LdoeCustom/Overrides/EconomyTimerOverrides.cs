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
                    double compressionRatio = CompressRecipeTimers(wb);
                    ScaleFuelTimers(wb, compressionRatio);
                    if (wb.TryGetValue("min_repair_time", out object mrt) && mrt != null)
                    {
                        wb["min_repair_time"] = 2L;
                    }
                    if (wb.TryGetValue("time_to_repair_one_percent_durability", out object trp) && trp != null)
                    {
                        wb["time_to_repair_one_percent_durability"] = 0.05;
                    }
                    wb["skip_by_coins_possibility"] = false;
                    wb["skip_by_ads_possibility"] = false;
                    wb["can_skip_by_coins"] = false;
                    wb["can_skip_by_ads"] = false;
                }
            }

            IDictionary<string, object> amounts = MaterializeSectionShallow(repositories, "amounts");
            if (amounts != null && amounts.ContainsKey("growth_points_speed_amount"))
            {
                amounts["growth_points_speed_amount"] = MakeDict("type", "single", "amount", 40.0);
            }
        }

        private static double CompressRecipeTimers(Dictionary<string, object> wb)
        {
            if (!wb.TryGetValue("recipes", out object obj) || !(obj is Dictionary<string, object> table))
            {
                return 0.02;
            }
            List<string> keys = new List<string>(table.Keys);
            double sumOrig = 0.0;
            double sumNew = 0.0;
            int counted = 0;

            for (int i = 0; i < keys.Count; i++)
            {
                string k = keys[i];
                double origSecs = ExtractSeconds(table[k]);
                if (origSecs <= 0.0)
                {
                    continue;
                }

                long targetSecs = MapRecipeSeconds(origSecs);
                table[k] = targetSecs;
                sumOrig += origSecs;
                sumNew += targetSecs;
                counted++;
            }

            if (counted == 0 || sumOrig <= 0.0)
            {
                return 0.02;
            }
            return sumNew / sumOrig;
        }

        private static void ScaleFuelTimers(Dictionary<string, object> wb, double ratio)
        {
            if (!wb.TryGetValue("fuel", out object obj) || !(obj is Dictionary<string, object> table))
            {
                return;
            }
            List<string> keys = new List<string>(table.Keys);
            for (int i = 0; i < keys.Count; i++)
            {
                string k = keys[i];
                if (table[k] != null && !(table[k] is IDictionary<string, object>))
                {
                    double origSecs = Convert.ToDouble(table[k]);
                    if (origSecs > 0.0)
                    {
                        long scaled = Math.Max(2L, (long)Math.Round(origSecs * ratio));
                        table[k] = scaled;
                    }
                }
            }
        }

        private static long MapRecipeSeconds(double origSecs)
        {
            if (origSecs <= 2.0)
            {
                return Math.Max(1L, (long)Math.Round(origSecs));
            }
            if (origSecs <= 600.0)
            {
                return 2L;
            }
            if (origSecs <= 3600.0)
            {
                return 3L;
            }
            return 4L;
        }

        private static double ExtractSeconds(object raw)
        {
            if (raw == null)
            {
                return 0.0;
            }
            if (raw is IDictionary<string, object> dict)
            {
                if (dict.TryGetValue("amount", out object amtObj) && amtObj != null && !(amtObj is IDictionary<string, object>))
                {
                    return Convert.ToDouble(amtObj);
                }
                return 0.0;
            }
            try
            {
                return Convert.ToDouble(raw);
            }
            catch
            {
                return 0.0;
            }
        }
    }
}
