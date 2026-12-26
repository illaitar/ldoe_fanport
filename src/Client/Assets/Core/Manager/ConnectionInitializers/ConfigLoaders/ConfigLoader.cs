using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Any.BuildExtensions;
using Assets.Core.Extensions;
using Assets.Core.Helpers;
using Assets.Core.Manager.BtlConnectManager;
using Assets.Core.Manager.Requests;
using Client.Models.References.ReferencesLoaders.Loaders;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Kefir;
using Utils;

namespace Assets.Core.Manager.ConnectionInitializers.ConfigLoaders
{
    public class ConfigLoader : IConfigLoader
    {
        private readonly GameManager _manager;
        private readonly ConnectionParams _connectionParams;
        private readonly IConfigUrlParametrizer _urlParametrizer;
        private readonly ConfigUrlsProvider _urlsProvider;
        private readonly IMaintenanceAllowedDeviceIds _maintenanceAllowedDeviceIds;
        private int _urlIndex;

        public ConfigLoader(
            GameManager manager,
            ConnectionParams connectionParams,
            IConfigUrlParametrizer urlParametrizer,
            ConfigUrlsProvider urlsProvider,
            IMaintenanceAllowedDeviceIds maintenanceAllowedDeviceIds)
        {
            _manager = manager;
            _connectionParams = connectionParams;
            _urlParametrizer = urlParametrizer;
            _urlsProvider = urlsProvider;
            _maintenanceAllowedDeviceIds = maintenanceAllowedDeviceIds;
        }

        public async IAwaiter<ValueTuple<ConnectionInfo, bool, ConfigLoaderErrors, string>> LoadConfig()
        {
            byte[] response;
            if (Platform.CurrentEnvironment == Platform.Environment.Editor
                && Options.LdoezConfig == AppConfig.Local
                && !Options.IsExternalOfflineServer)
            {
                response = new LocalCacheConfigLoader().Load();
            }
            else if (BuildEmbeddedContent.Config != null)
            {
                response = BuildEmbeddedContent.Config;
            }
            else
            {
                ValueTuple<bool, string, byte[]> remote = await LoadRemoteConfig(_urlsProvider.GetNextUrl());
                if (!remote.Item1)
                {
                    return new ValueTuple<ConnectionInfo, bool, ConfigLoaderErrors, string>(null, false, ConfigLoaderErrors.RequestError, remote.Item2);
                }
                response = remote.Item3;
            }
            return BuildConnectionInfo(response);
        }

        private async IAwaiter<ValueTuple<bool, string, byte[]>> LoadRemoteConfig(string url)
        {
            ValueTuple<bool, string, string, string, byte[]> result = await SendGetBytesRequest(url);
            if (result.Item1)
            {
                return new ValueTuple<bool, string, byte[]>(true, result.Item2, result.Item5);
            }
            return new ValueTuple<bool, string, byte[]>(false, result.Item2, result.Item5);
        }

        private async IAwaiter<ValueTuple<bool, string, string, string, byte[]>> SendGetBytesRequest(string url)
        {
            GetByteRequest request = (GetByteRequest)await _manager.RequestManager.SendGetBytesRequest(
                5f,
                _urlParametrizer.Beautify(url),
                null,
                null,
                false);
            string error = request.GetError();
            if (!string.IsNullOrEmpty(error))
            {
                return new ValueTuple<bool, string, string, string, byte[]>(
                    false,
                    error,
                    request.GetResponseHeaders().ToBeautifiedString(),
                    request.GetAbsoluteUri(),
                    Array.Empty<byte>());
            }
            return new ValueTuple<bool, string, string, string, byte[]>(
                true,
                "",
                request.GetResponseHeaders().ToBeautifiedString(),
                request.GetAbsoluteUri(),
                request.GetByteResponse());
        }

        private ValueTuple<ConnectionInfo, bool, ConfigLoaderErrors, string> BuildConnectionInfo(byte[] response)
        {
            if (response == null || response.Length == 0)
            {
                return new ValueTuple<ConnectionInfo, bool, ConfigLoaderErrors, string>(
                    null,
                    false,
                    ConfigLoaderErrors.EmptyResult,
                    "The byte response was either empty or null");
            }

            IEither<ValueTuple<string, GzipDecompressError>, byte[]> decompressRequest = DataUtility.TryDecompressGzip(response);
            if (decompressRequest.IsLeft)
            {
                return ProcessDecompressFail(response, decompressRequest);
            }

            byte[] decompressedResponse = decompressRequest.AsRight;
            IEither<string, string> stringResponseRequest = DataUtility.TryParseAsUtf8String(decompressedResponse);
            if (stringResponseRequest.IsLeft)
            {
                return ProcessStringParseFail(decompressedResponse, stringResponseRequest);
            }

            string stringResponse = stringResponseRequest.AsRight;
            IEither<string, IDictionary<string, object>> dictionaryParseRequest = DataUtility.TryParseAsStringObjectDictionary(stringResponse);
            if (dictionaryParseRequest.IsLeft)
            {
                return ProcessDictionaryParseFail(dictionaryParseRequest, stringResponse);
            }

            IDictionary<string, object> versionsNode = dictionaryParseRequest.AsRight.TryGetNode("versions");
            ConnectionInfo info = CreateConnectionInfo(versionsNode);
            ValueTuple<bool, ConfigLoaderErrors> checkResult = Check(versionsNode);
            if (!checkResult.Item1)
            {
                return new ValueTuple<ConnectionInfo, bool, ConfigLoaderErrors, string>(
                    info,
                    false,
                    checkResult.Item2,
                    string.Format("CheckResult fail: '{0}'", checkResult.Item2));
            }

            return new ValueTuple<ConnectionInfo, bool, ConfigLoaderErrors, string>(
                info,
                true,
                ConfigLoaderErrors.None,
                string.Empty);
        }

        private ValueTuple<ConnectionInfo, bool, ConfigLoaderErrors, string> ProcessDecompressFail(
            byte[] response,
            IEither<ValueTuple<string, GzipDecompressError>, byte[]> decompressRequest)
        {
            ValueTuple<string, GzipDecompressError> left = decompressRequest.AsLeft;
            string errorMessage = "Decompress response failed, response: " + left.Item1 + ", error: " + left.Item2.ToString();
            string message;
            if (left.Item2 != GzipDecompressError.NotAGzip)
            {
                message = "Response appears to be a valid .gz archive, but we failed to parse it for reason: '"
                    + errorMessage
                    + "', with error: '"
                    + left.Item2.ToString()
                    + "'";
            }
            else
            {
                IEither<string, string> utf8 = DataUtility.TryParseAsUtf8String(response);
                if (utf8.IsLeft)
                {
                    IEither<string, string> hex = DataUtility.TryHexDump(DataUtility.GetArrayPreview(response, 1000));
                    if (hex.IsLeft)
                    {
                        message = "Both utf-8 string parse and hex dump of response preview failed: '" + hex.AsLeft + "'";
                    }
                    else
                    {
                        message = "Response was neither a .gz archive or a utf-8 string, but we managed to get a hex dump of bytes preview: '" + hex.AsRight + "'";
                    }
                }
                else
                {
                    message = "Response was not a .gz archive, but appears to be a valid utf-8 string. First 500 characters: '"
                        + utf8.AsRight.SafeGetFirstCharactersSubstring(500)
                        + "'";
                }
            }

            return new ValueTuple<ConnectionInfo, bool, ConfigLoaderErrors, string>(
                null,
                false,
                ConfigLoaderErrors.ParseException,
                message);
        }

        private ValueTuple<ConnectionInfo, bool, ConfigLoaderErrors, string> ProcessStringParseFail(
            byte[] decompressedResponse,
            IEither<string, string> stringResponseRequest)
        {
            IEither<string, string> hex = DataUtility.TryHexDump(DataUtility.GetArrayPreview(decompressedResponse, 100));
            string hexPreview = hex.IsRight ? hex.AsRight : "null";
            string hexError = hex.IsLeft ? hex.AsLeft : "null";
            string message = "The response appears to be a valid .gz archive, but we failed to parse it as a utf-8 string: '"
                + stringResponseRequest.AsLeft
                + "'. Hex dump of array preview: "
                + hexPreview
                + ", hex dump error: "
                + hexError;
            return new ValueTuple<ConnectionInfo, bool, ConfigLoaderErrors, string>(
                null,
                false,
                ConfigLoaderErrors.ParseException,
                message);
        }

        private ValueTuple<ConnectionInfo, bool, ConfigLoaderErrors, string> ProcessDictionaryParseFail(
            IEither<string, IDictionary<string, object>> dictionaryParseRequest,
            string stringResponse)
        {
            string message = "The response appears to be both a valid .gz archive and a utf-8 string, but we failed to parse it as dictionary: '"
                + dictionaryParseRequest.AsLeft
                + "'. First 500 characters: "
                + stringResponse.SafeGetFirstCharactersSubstring(500);
            return new ValueTuple<ConnectionInfo, bool, ConfigLoaderErrors, string>(
                null,
                false,
                ConfigLoaderErrors.ParseException,
                message);
        }

        private ConnectionInfo CreateConnectionInfo(IDictionary<string, object> versionsNode)
        {
            IDictionary<string, object> versionNode = versionsNode.TryGetNode(_manager.Version.GetValue().ToString());
            UiTestSettingsContainer.ApplyConfigOverride(versionNode);
            return new ConnectionInfo(versionNode, _connectionParams.HttpDefaultTimeout, _manager.Platform);
        }

        private ValueTuple<bool, ConfigLoaderErrors> Check(IDictionary<string, object> versionsNode)
        {
            if (versionsNode.Count == 0)
            {
                return new ValueTuple<bool, ConfigLoaderErrors>(false, ConfigLoaderErrors.FailNode);
            }

            IDictionary<string, object> versionNode = versionsNode.TryGetNode(_manager.Version.GetValue().ToString());
            if (versionNode.Count == 0)
            {
                return new ValueTuple<bool, ConfigLoaderErrors>(false, ConfigLoaderErrors.FailVersion);
            }

            if (!versionNode.GetStringList("platform").Contains(_manager.Platform))
            {
                return new ValueTuple<bool, ConfigLoaderErrors>(false, ConfigLoaderErrors.FailPlatform);
            }

            if (versionNode.GetStringList("maintenance").Contains(_manager.Platform))
            {
                string deviceId = _manager.Context.AppClientInfo.DeviceId;
                if (!_maintenanceAllowedDeviceIds.IsAllowed(deviceId))
                {
                    return new ValueTuple<bool, ConfigLoaderErrors>(false, ConfigLoaderErrors.FailMaintenance);
                }
            }

            return new ValueTuple<bool, ConfigLoaderErrors>(true, ConfigLoaderErrors.Fail);
        }

        private void Log(string message)
        {
            CrashlyticsManager.LogCustom("[config_loader] " + message);
        }
    }
}
