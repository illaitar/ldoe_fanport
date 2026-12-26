// PORTED_CLASS: Assets.Core.Manager.IAPManagers.OPS.OpsUrls
using System.Linq;
using Extensions;

namespace Assets.Core.Manager.IAPManagers.OPS
{
    public class OpsUrls
    {
        private readonly global::Assets.Core.Any.SwitchModel<string> _urls;

        // PORTED_RVA: 0x5862aac
        public string Current => _urls.Current;

        // PORTED_RVA: 0x5862afc
        public int Count => _urls.Count;

        // PORTED_RVA: 0x5862b4c
        public string PendingOrders => Current + "/orders/pending";

        // PORTED_RVA: 0x5862b9c
        public string Consume => Current + "/orders/consume";

        // PORTED_RVA: 0x5862bec
        public string Socket => ToWebSocketScheme(Current) + "/gate";

        // PORTED_RVA: 0x5862d38
        public string ApiHealth => Current + "/api/health";

        // PORTED_RVA: 0x5862d88
        public string XsollaToken => Current + "/integration/xsolla/payments/token";

        // PORTED_RVA: 0x5862dd8
        public string YookassaOrder => Current + "/yookassa/order";

        // PORTED_RVA: 0x5862a04
        public string YookassaItems => Current + "/yookassa/items";

        // PORTED_RVA: 0x5862e28
        // PORTED_RVA: 0x58630c4
        public OpsUrls(global::System.Collections.Generic.IDictionary<string, object> node)
        {
            string[] urls = node.GetUrls("urls", "url").Select(url => url.TrimEnd('/')).ToArray();
            _urls = new global::Assets.Core.Any.SwitchModel<string>(urls);
        }

        // PORTED_RVA: 0x5863004
        public void SwitchToNext()
        {
            _urls.SwitchToNext();
        }

        // PORTED_RVA: 0x5862c40
        private static string ToWebSocketScheme(string httpUrl)
        {
            if (httpUrl.StartsWith("https://", global::System.StringComparison.OrdinalIgnoreCase))
            {
                return "wss://" + httpUrl.Substring("https://".Length);
            }

            if (httpUrl.StartsWith("http://", global::System.StringComparison.OrdinalIgnoreCase))
            {
                return "ws://" + httpUrl.Substring("http://".Length);
            }

            return httpUrl;
        }
    }
}
