// PORTED_CLASS: Assets.Core.Net.ConnectionHelper
namespace Assets.Core.Net
{
    public class ConnectionHelper
    {
        private static readonly string[] _connectionProbeAddresses = new string[]
        {
            "google.com",
            "ya.ru",
            "bing.com",
            "one.one.one.one"
        };

        private const int _connectionProbeTimeoutInSeconds = 5;

        // PORTED_RVA: 0x57669fc
        public static global::Assets.Core.Net.ConnectionStatus GetConnectionStatus(string status)
        {
            switch (status)
            {
                case "no_internet_connection":
                    return global::Assets.Core.Net.ConnectionStatus.NoInternetConnection;
                case "already_connected":
                    return global::Assets.Core.Net.ConnectionStatus.AlreadyConnected;
                case "unauthenticated":
                    return global::Assets.Core.Net.ConnectionStatus.Unauthenticated;
                case "not_authorize":
                    return global::Assets.Core.Net.ConnectionStatus.NotAuthorize;
                case "too_many_services":
                    return global::Assets.Core.Net.ConnectionStatus.TooManyServices;
                case "restarting":
                    return global::Assets.Core.Net.ConnectionStatus.Restarting;
                case "sign_in_required":
                    return global::Assets.Core.Net.ConnectionStatus.SignInRequired;
                case "sign_in_required_already_bound":
                    return global::Assets.Core.Net.ConnectionStatus.SignInRequiredAlreadyBound;
                case "sign_in_required_banned":
                    return global::Assets.Core.Net.ConnectionStatus.SignInRequiredBanned;
                default:
                    return global::Assets.Core.Net.ConnectionStatus.Unknown;
            }
        }

        // PORTED_RVA: 0x5766ca8
        public static global::Framework.Legacy.Core.Awaiter.IAwaiter<global::System.ValueTuple<bool, string>> IsInternetAvailableForLoading()
        {
            return IsConnectedToInternet();
        }

        // PORTED_RVA: 0x5766cf4
        public static async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::System.ValueTuple<bool, string>> IsConnectedToInternet()
        {
            if (global::UnityEngine.Application.internetReachability == global::UnityEngine.NetworkReachability.NotReachable)
            {
                return new global::System.ValueTuple<bool, string>(false, "NetworkReachability.NotReachable");
            }

            global::System.Collections.Generic.List<global::UnityEngine.Networking.UnityWebRequest> requests =
                new global::System.Collections.Generic.List<global::UnityEngine.Networking.UnityWebRequest>(_connectionProbeAddresses.Length);
            try
            {
                for (int i = 0; i < _connectionProbeAddresses.Length; i++)
                {
                    global::UnityEngine.Networking.UnityWebRequest request = global::UnityEngine.Networking.UnityWebRequest.Head(_connectionProbeAddresses[i]);
                    request.timeout = _connectionProbeTimeoutInSeconds;
                    request.SendWebRequest();
                    requests.Add(request);
                }

                await global::Assets.Core.Extensions.AsyncExtensions.WaitForConditionAsync(() => AnyProbeSucceeded(requests) || AllProbesDone(requests));
                if (AnyProbeSucceeded(requests))
                {
                    return new global::System.ValueTuple<bool, string>(true, "ok");
                }

                return new global::System.ValueTuple<bool, string>(false, DescribeFailedProbes(requests));
            }
            catch (global::System.Exception ex)
            {
                global::Assets.Core.Manager.CrashlyticsManager.LogCustom(
                    string.Format("[connection_helper] Exception while checking internet connection, exception {0}", ex));
                return new global::System.ValueTuple<bool, string>(false, ex.Message);
            }
            finally
            {
                foreach (global::UnityEngine.Networking.UnityWebRequest request in requests)
                {
                    request.Dispose();
                }
            }
        }

        // PORTED_RVA: 0x5766da8
        private static bool AnyProbeSucceeded(global::System.Collections.Generic.List<global::UnityEngine.Networking.UnityWebRequest> requests)
        {
            foreach (global::UnityEngine.Networking.UnityWebRequest request in requests)
            {
                if (request.result == global::UnityEngine.Networking.UnityWebRequest.Result.Success)
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x5766ee4
        private static bool AllProbesDone(global::System.Collections.Generic.List<global::UnityEngine.Networking.UnityWebRequest> requests)
        {
            foreach (global::UnityEngine.Networking.UnityWebRequest request in requests)
            {
                if (!request.isDone)
                {
                    return false;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x5767028
        private static string DescribeFailedProbes(global::System.Collections.Generic.List<global::UnityEngine.Networking.UnityWebRequest> requests)
        {
            global::System.Collections.Generic.List<string> results = new global::System.Collections.Generic.List<string>(requests.Count);
            foreach (global::UnityEngine.Networking.UnityWebRequest request in requests)
            {
                results.Add(string.Format("{0}: {1}", request.uri?.Host, request.result));
            }

            return "connection probes failed: " + string.Join(", ", results);
        }

        // PORTED_RVA: 0x5767328
        public static global::Framework.Legacy.Core.Either.IEither<string, global::System.Net.IPAddress[]> SafeResolveDnsFromFullUrl(string fullUrl)
        {
            try
            {
                global::System.Net.IPAddress[] addresses = global::System.Net.Dns.GetHostAddresses(new global::System.Uri(fullUrl).Host);
                if (addresses.Length == 0)
                {
                    return new global::Framework.Legacy.Core.Either.Left<string, global::System.Net.IPAddress[]>("No ip addresses were resolved");
                }

                return new global::Framework.Legacy.Core.Either.Right<string, global::System.Net.IPAddress[]>(addresses);
            }
            catch (global::System.Exception ex)
            {
                return new global::Framework.Legacy.Core.Either.Left<string, global::System.Net.IPAddress[]>(ex.ToString());
            }
        }

        // PORTED_RVA: 0x5767520
        public static async global::Framework.Legacy.Core.Awaiter.IAwaiter<bool> CheckConnectionByHeadRequest(string url, int timeoutInSeconds = 10)
        {
            try
            {
                global::UnityEngine.Networking.UnityWebRequest request = global::UnityEngine.Networking.UnityWebRequest.Head(url);
                request.timeout = timeoutInSeconds;
                global::UnityEngine.Networking.UnityWebRequestAsyncOperation operation = request.SendWebRequest();
                await global::Assets.Core.Extensions.AsyncExtensions.WaitForConditionAsync(() => operation.isDone);
                return request.result == global::UnityEngine.Networking.UnityWebRequest.Result.Success;
            }
            catch (global::System.Exception ex)
            {
                global::Assets.Core.Manager.CrashlyticsManager.LogCustom(
                    string.Format("[connection_helper] Exception while checking connection by head request, url {0}, exception {1}", url, ex));
                return false;
            }
        }

        // PORTED_RVA: 0x57675fc
        public static async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::System.ValueTuple<bool, double>> CheckPing(string url, double timeoutInSeconds = 5d)
        {
            global::System.Net.IPHostEntry entry = await global::System.Net.Dns.GetHostEntryAsync(new global::System.Uri(url).Host);
            return await CheckPing(entry.AddressList[0], timeoutInSeconds);
        }

        // PORTED_RVA: 0x57676d8
        public static async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::System.ValueTuple<bool, double>> CheckPing(global::System.Net.IPAddress address, double timeoutInSeconds = 5d)
        {
            global::UnityEngine.Ping ping = new global::UnityEngine.Ping(address.ToString());
            global::System.DateTime start = global::System.DateTime.Now;
            await global::Assets.Core.Extensions.AsyncExtensions.WaitForConditionAsync(() => ping.isDone || (global::System.DateTime.Now - start).TotalSeconds > timeoutInSeconds);
            bool isDone = ping.isDone;
            ping.DestroyPing();
            double elapsed = (global::System.DateTime.Now - start).TotalSeconds;
            return new global::System.ValueTuple<bool, double>(isDone, elapsed);
        }

        // PORTED_RVA: 0x57677b4
        public static string GetConnectionType()
        {
            switch (global::UnityEngine.Application.internetReachability)
            {
                case global::UnityEngine.NetworkReachability.NotReachable:
                    return "not_reachable";
                case global::UnityEngine.NetworkReachability.ReachableViaCarrierDataNetwork:
                    return "lte";
                case global::UnityEngine.NetworkReachability.ReachableViaLocalAreaNetwork:
                    return "wifi";
                default:
                    return "unknown";
            }
        }

        // PORTED_RVA: 0x576785c
        public ConnectionHelper()
        {
        }
    }
}
