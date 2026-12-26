using System;
using System.Threading.Tasks;
using Assets.Core.Any.BuildExtensions;
using Assets.Core.Extensions;
using Assets.Core.Net;
using Framework.Legacy.Core.Awaiter;
using Utils;

namespace Assets.Core.Manager.ConnectionInitializers.ConfigLoaders
{
    public class AttemptsConfigLoader : IConfigLoader
    {
        private readonly int _maxAttempts;
        private readonly int _attemptsCountBeforeDelay;
        private readonly IConfigLoader _loader;
        private const int _failDelayMilliseconds = 10;

        public int LoadAttempts { get; private set; }

        public AttemptsConfigLoader(int maxAttempts, int attemptsCountBeforeDelay, IConfigLoader loader)
        {
            _maxAttempts = maxAttempts;
            _attemptsCountBeforeDelay = attemptsCountBeforeDelay;
            _loader = loader;
        }

        public async IAwaiter<ValueTuple<ConnectionInfo, bool, ConfigLoaderErrors, string>> LoadConfig()
        {
            ValueTuple<ConnectionInfo, bool, ConfigLoaderErrors, string> result = default;
            while (LoadAttempts < _maxAttempts)
            {
                result = await TryLoadFromAddresses();
                if (result.Item2 || IsValidError(result.Item3))
                {
                    return result;
                }
                await Task.Delay(_failDelayMilliseconds).ContinueInMainThread();
                LoadAttempts++;
            }
            return result;
        }

        private async IAwaiter<ValueTuple<ConnectionInfo, bool, ConfigLoaderErrors, string>> TryLoadFromAddresses()
        {
            if (Options.FailConfigLoad)
            {
                return new ValueTuple<ConnectionInfo, bool, ConfigLoaderErrors, string>(null, false, ConfigLoaderErrors.Fail, "cheat_fail");
            }

            if (BuildEmbeddedContent.Config == null)
            {
                ValueTuple<bool, string> internet = await ConnectionHelper.IsInternetAvailableForLoading();
                if (!internet.Item1)
                {
                    return new ValueTuple<ConnectionInfo, bool, ConfigLoaderErrors, string>(
                        null,
                        false,
                        ConfigLoaderErrors.RequestError,
                        "isConnectedToInternet false, reason: '" + internet.Item2 + "'");
                }
            }

            ValueTuple<ConnectionInfo, bool, ConfigLoaderErrors, string> result = default;
            for (int i = 0; i < _attemptsCountBeforeDelay; i++)
            {
                result = await _loader.LoadConfig();
                if (result.Item2 || IsValidError(result.Item3))
                {
                    return result;
                }
                await Task.Yield();
            }
            return result;
        }

        private bool IsValidError(ConfigLoaderErrors loadResultError)
        {
            return (uint)(loadResultError - ConfigLoaderErrors.PlatformRemoved) < 5u;
        }

        private void Log(string message)
        {
            CrashlyticsManager.LogCustom("[attempts_config_loader] " + message);
        }
    }
}
