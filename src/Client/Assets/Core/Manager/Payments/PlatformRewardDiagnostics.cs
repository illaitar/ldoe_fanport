// PORTED_CLASS: Assets.Core.Manager.Payments.PlatformRewardDiagnostics
using System.Collections.Generic;
using System.Text;

namespace Assets.Core.Manager.Payments
{
    public static class PlatformRewardDiagnostics
    {
        public const string LogPrefix = "[GPGS Reward]";

        // PORTED_RVA: 0x5807ef8
        public static string BuildConfigurationReport(IReadOnlyCollection<string> rewardShopActionIds, IReadOnlyDictionary<string, string> storeProductShopActions, ICollection<string> googleTransactionList)
        {
            if (rewardShopActionIds == null || rewardShopActionIds.Count == 0)
            {
                return "no reward shop actions configured";
            }
            StringBuilder builder = new StringBuilder();
            foreach (string rewardShopActionId in rewardShopActionIds)
            {
                bool found = false;
                if (storeProductShopActions != null)
                {
                    foreach (KeyValuePair<string, string> pair in storeProductShopActions)
                    {
                        if (pair.Value == rewardShopActionId)
                        {
                            bool inGoogleList = googleTransactionList != null && googleTransactionList.Contains(pair.Key);
                            AppendLine(builder, string.Concat(new string[]
                            {
                                rewardShopActionId,
                                ": product '",
                                pair.Key,
                                "', google_list=",
                                inGoogleList ? "yes" : "NO"
                            }));
                            found = true;
                        }
                    }
                }
                if (!found)
                {
                    AppendLine(builder, rewardShopActionId + ": no store product");
                }
            }
            return builder.ToString();
        }

        // PORTED_RVA: 0x5808760
        private static void AppendLine(StringBuilder builder, string line)
        {
            if (builder.Length > 0)
            {
                builder.Append('\n');
            }
            builder.Append(line);
        }
    }
}
