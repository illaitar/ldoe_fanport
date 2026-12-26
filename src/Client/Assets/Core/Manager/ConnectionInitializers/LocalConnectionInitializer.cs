using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using Assets.Core.Exceptions;
using Assets.Core.Extensions;
using Assets.Core.Manager.BtlConnectManager;
using Assets.Core.Manager.ConnectionInitializers.ConfigLoaders;
using Assets.Core.Net;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Models.Unit;

namespace Assets.Core.Manager.ConnectionInitializers
{
    public class LocalConnectionInitializer : ConnectionInitializer
    {
        private const int RequestsMax = 32;
        private readonly AttemptsConfigLoader _loader;

        public LocalConnectionInitializer(GameManager manager, ConnectionParams connectionParams, IConfigUrlParametrizer urlParametrizer)
            : base(manager)
        {
            ConfigUrlsProvider urlsProvider = new ConfigUrlsProvider(manager.StartUrls);
            int attemptsCountBeforeDelay = manager.StartUrls.Count;
            MaintenanceAllowedDeviceIds maintenanceAllowedDeviceIds = new MaintenanceAllowedDeviceIds();
            ConfigLoader loader = new ConfigLoader(manager, connectionParams, urlParametrizer, urlsProvider, maintenanceAllowedDeviceIds);
            _loader = new AttemptsConfigLoader(RequestsMax, attemptsCountBeforeDelay, loader);
        }

        protected override void OnActivate()
        {
            _manager.RequestManager.Init(_manager, null);
            StartLoadConfig();
        }

        protected async void StartLoadConfig()
        {
            ValueTuple<ConnectionInfo, bool, ConfigLoaderErrors, string> loadResult = await _loader.LoadConfig();
            await OnLoadConfig(loadResult, _loader.LoadAttempts);
        }

        private async IAwaiter<Unit> OnLoadConfig(ValueTuple<ConnectionInfo, bool, ConfigLoaderErrors, string> loadResult, int loadAttempts)
        {
            if (loadResult.Item2)
            {
                CallInitialized(loadResult.Item1, loadAttempts);
                return Unit.unit;
            }

            switch (loadResult.Item3)
            {
                case ConfigLoaderErrors.EmptyResult:
                    await HandleError("empty_result", loadResult.Item4);
                    break;
                case ConfigLoaderErrors.ParseException:
                    await HandleError("parse_exception", loadResult.Item4);
                    break;
                case ConfigLoaderErrors.RequestError:
                    await HandleError("request_error", loadResult.Item4);
                    break;
                case ConfigLoaderErrors.Fail:
                    await HandleError("fail", loadResult.Item4);
                    break;
                case ConfigLoaderErrors.PlatformRemoved:
                    ShowPlatformRemoved();
                    break;
                case ConfigLoaderErrors.FailNode:
                    ShowNeedToUpdate("fail_node", loadResult.Item4, loadResult.Item1);
                    break;
                case ConfigLoaderErrors.FailVersion:
                    ShowNeedToUpdate("fail_version", loadResult.Item4, loadResult.Item1);
                    break;
                case ConfigLoaderErrors.FailMaintenance:
                    _manager.ModalDialogsManager.ShowMaintenanceDialog();
                    break;
                case ConfigLoaderErrors.FailPlatform:
                    ShowNeedToUpdate("fail_platform", loadResult.Item4, loadResult.Item1);
                    break;
            }

            return Unit.unit;
        }

        private void ShowNeedToUpdate(string analyticsError, string errorDescription, ConnectionInfo connectionInfo)
        {
            _manager.ModalDialogsManager.UpdateGameDialogController.SetupParams(new Dictionary<string, object>
            {
                { "connection_info", connectionInfo }
            });
            _manager.ModalDialogsManager.UpdateGameDialogController.Show();
        }

        private async IAwaiter<Unit> HandleError(string analyticsError, string errorDescription)
        {
            string metadata = await GetLoadErrorMetadata();
            CrashlyticsManager.LogCustom("step 2 config load error metadata: " + metadata);
            string message = "step 2 config load error '" + analyticsError + "': " + errorDescription + ". Metadata: " + metadata;
            CrashlyticsManager.LogException(new FirstCustomException(message, new StackTrace().ToString()));
            _manager.ModalDialogsManager.ShowConnectionLostDialog("");
            return Unit.unit;
        }

        private async IAwaiter<string> GetLoadErrorMetadata()
        {
            ValueTuple<bool, string> connection = await ConnectionHelper.IsConnectedToInternet();
            string dnsMetadata = GetDnsResolutionMetadata();
            return string.Format(
                "System locale: {0}. System timezone: {1}. Connected to the internet: {2}, reason '{3}'. DNS resolution metadata: {4}",
                CultureInfo.CurrentCulture.Name,
                TimeZoneInfo.Local.StandardName,
                connection.Item1,
                connection.Item2,
                dnsMetadata);
        }

        private string GetDnsResolutionMetadata()
        {
            string result = "";
            foreach (string url in _manager.StartUrls)
            {
                IEither<string, IPAddress[]> resolved = ConnectionHelper.SafeResolveDnsFromFullUrl(url);
                result = result + "- " + url + ": ";
                if (resolved.IsLeft)
                {
                    result = result + "fail, reason '" + resolved.AsLeft + "'. ";
                }
                else
                {
                    result = result + resolved.AsRight.ToBeautifiedString() + ". ";
                }
            }
            return result;
        }

        private void ShowPlatformRemoved()
        {
            _manager.CryptoManager.Init(_manager, null);
            string uid = _manager.CryptoManager.GetData(_manager.References).TryGetNode("player").GetString("socket_uid", "");
            _manager.ModalDialogsManager.ShowPlatformRemovedDialog(uid);
        }

        protected override void OnDeactivate()
        {
        }
    }
}
