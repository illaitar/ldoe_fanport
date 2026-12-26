using global::Assets.Core.Extensions;

namespace Assets.Core.Manager.GameLoader.GameLoadSteps
{
    public class GetDeviceIdStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        private readonly global::Client.LdoeKeyStore.IKeyStoreWrapper _keyStore;
        private const string _deviceIdKey = "device_id";

        public override string StepId => "get_device_id";
        public override string StepDescription => "Получаем deviceId из персистентного хранилища (KeyStore)";

        public GetDeviceIdStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.IGameManagerContext context, global::Client.LdoeKeyStore.IKeyStoreWrapper keyStore)
            : base(manager, context)
        {
            _keyStore = keyStore;
        }

        protected override async void OnLoad()
        {
            global::Framework.Core.Either.IEither<global::Framework.Core.Unit.Unit, global::Framework.Core.Either.IEither<string, global::Framework.Core.Maybe.IMaybe<string>>> result =
                await _keyStore.Get(_deviceIdKey).WithTimeoutWhileResponsive(global::System.TimeSpan.FromSeconds(10.0));

            if (result.IsLeft)
            {
                global::Assets.Core.Manager.CrashlyticsManager.LogCustom("[device] DeviceId source=timeout_fallback");
                global::Assets.Core.Manager.CrashlyticsManager.LogException(
                    new global::Assets.Core.Exceptions.FirstCustomException(
                        "Fail to get DeviceId due to timeout",
                        new global::System.Diagnostics.StackTrace().ToString()));
                _context.AppClientInfo.DeviceId = GetDeviceId();
            }
            else
            {
                global::Framework.Core.Either.IEither<string, global::Framework.Core.Maybe.IMaybe<string>> readResult = result.AsRight;
                if (readResult.IsLeft)
                {
                    global::Assets.Core.Manager.CrashlyticsManager.LogCustom("[device] DeviceId source=generated_after_read_failure reason=" + readResult.AsLeft);
                    GenerateDeviceId(_keyStore);
                }
                else
                {
                    global::Framework.Core.Maybe.IMaybe<string> maybeDeviceId = readResult.AsRight;
                    if (maybeDeviceId.IsJust && !string.IsNullOrEmpty(maybeDeviceId.AsJust))
                    {
                        _context.AppClientInfo.DeviceId = maybeDeviceId.AsJust;
                        global::Assets.Core.Manager.CrashlyticsManager.LogCustom("[device] DeviceId source=stored");
                    }
                    else
                    {
                        global::Assets.Core.Manager.CrashlyticsManager.LogCustom("[device] DeviceId source=generated");
                        GenerateDeviceId(_keyStore);
                    }
                }
            }

            CallCompleted();
        }

        private void GenerateDeviceId(global::Client.LdoeKeyStore.IKeyStoreWrapper keyStore)
        {
            string deviceId = GetDeviceId();
            _context.AppClientInfo.DeviceId = deviceId;
            _ = FireAndForgetPut(keyStore, _deviceIdKey, deviceId);
        }

        private static string GetDeviceId()
        {
            if (global::Assets.Core.Any.Platform.CurrentEnvironment == global::Assets.Core.Any.Platform.Environment.Editor)
            {
                return global::Client.Auth.Storage.DeviceIdFactory.ReadEditorFileOrCreate();
            }

            return global::UnityEngine.SystemInfo.deviceUniqueIdentifier;
        }

        private async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Custom.Async.Unit> FireAndForgetPut(
            global::Client.LdoeKeyStore.IKeyStoreWrapper keyStore,
            string key,
            string value)
        {
            global::Framework.Core.Either.IEither<global::Framework.Core.Unit.Unit, global::Framework.Core.Either.IEither<string, global::Framework.Core.Unit.Unit>> result =
                await keyStore.Put(key, value).WithTimeoutWhileResponsive(global::System.TimeSpan.FromSeconds(10.0));

            if (!result.IsRight)
            {
                global::Assets.Core.Manager.CrashlyticsManager.LogException(
                    new global::Assets.Core.Exceptions.FirstCustomException(
                        "[" + StepId + "] Timed out on put operation",
                        new global::System.Diagnostics.StackTrace().ToString()));
            }
            else
            {
                global::Framework.Core.Either.IEither<string, global::Framework.Core.Unit.Unit> putResult = result.AsRight;
                if (putResult.IsLeft)
                {
                    global::Assets.Core.Manager.CrashlyticsManager.LogException(
                        new global::Assets.Core.Exceptions.FirstCustomException(
                            "[" + StepId + "] Storage error: " + putResult.AsLeft,
                            new global::System.Diagnostics.StackTrace().ToString()));
                }
            }

            return global::Framework.Legacy.Core.Custom.Async.Unit.unit;
        }
    }
}
