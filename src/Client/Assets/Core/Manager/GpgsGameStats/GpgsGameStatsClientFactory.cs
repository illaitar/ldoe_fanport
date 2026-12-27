// PORTED_CLASS: Assets.Core.Manager.GpgsGameStats.GpgsGameStatsClientFactory
namespace Assets.Core.Manager.GpgsGameStats
{
    public static class GpgsGameStatsClientFactory
    {
        private sealed class PlayGamesGpgsGameStatsClient : global::Assets.Core.Manager.GpgsGameStats.IGpgsGameStatsClient, global::Assets.Core.Manager.Gpgs.IGpgsClient
        {
            // PORTED_RVA: 0x5868c04
            public string Name => "Google Play Games";

            // PORTED_RVA: 0x5868c44
            public bool IsAvailable => global::UnityEngine.Application.platform == global::UnityEngine.RuntimePlatform.Android && global::GooglePlayGames.PlayGamesPlatform.Instance != null;

            // PORTED_RVA: 0x5868c4c
            public bool IsAuthenticated => global::GooglePlayGames.PlayGamesPlatform.Instance != null && global::GooglePlayGames.PlayGamesPlatform.Instance.IsAuthenticated();

            // PORTED_RVA: 0x5868c6c
            // PORTED_RVA: 0x58691c0
            public void Authenticate(global::System.Action<bool> callback)
            {
                if (global::GooglePlayGames.PlayGamesPlatform.Instance == null)
                {
                    callback?.Invoke(false);
                    return;
                }
                global::GooglePlayGames.PlayGamesPlatform.Instance.Authenticate(status =>
                {
                    callback?.Invoke(status == global::GooglePlayGames.BasicApi.SignInStatus.Success);
                });
            }

            // PORTED_RVA: 0x5868d4c
            public void RecordEvent(global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEvent gameStatEvent)
            {
                if (!IsAuthenticated)
                {
                    return;
                }

                RecordInternal(gameStatEvent);
            }

            // PORTED_RVA: 0x5869190
            public void RequestEventsUpload()
            {
                if (!IsAuthenticated)
                {
                    return;
                }

                global::GooglePlayGames.PlayGamesPlatform.Instance.RequestEventsUpload();
            }

            // PORTED_RVA: 0x5868d70
            private void RecordInternal(global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEvent gameStatEvent)
            {
                global::GooglePlayGames.BasicApi.PlayerGameEvent.Builder builder = new global::GooglePlayGames.BasicApi.PlayerGameEvent.Builder(gameStatEvent.Name);
                foreach (global::System.Collections.Generic.KeyValuePair<string, object> pair in gameStatEvent.Properties)
                {
                    switch (pair.Value)
                    {
                        case string s:
                            builder.AddProperty(pair.Key, s);
                            break;
                        case long l:
                            builder.AddProperty(pair.Key, l);
                            break;
                        case double d:
                            builder.AddProperty(pair.Key, d);
                            break;
                        case bool b:
                            builder.AddProperty(pair.Key, b);
                            break;
                    }
                }

                global::GooglePlayGames.PlayGamesPlatform.Instance.RecordEvent(builder.Build());
            }

            // PORTED_RVA: 0x5868bfc
            public PlayGamesGpgsGameStatsClient()
            {
            }
        }

        private sealed class NoopGpgsGameStatsClient : global::Assets.Core.Manager.GpgsGameStats.IGpgsGameStatsClient, global::Assets.Core.Manager.Gpgs.IGpgsClient
        {
            // PORTED_RVA: 0x58691e4
            public string Name => "Noop";

            // PORTED_RVA: 0x5869224
            public bool IsAvailable => false;

            // PORTED_RVA: 0x586922c
            public bool IsAuthenticated => false;

            // PORTED_RVA: 0x5869234
            public void Authenticate(global::System.Action<bool> callback)
            {
                callback?.Invoke(false);
            }

            // PORTED_RVA: 0x5869250
            public void RecordEvent(global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEvent gameStatEvent)
            {
            }

            // PORTED_RVA: 0x5869254
            public void RequestEventsUpload()
            {
            }

            // PORTED_RVA: 0x5868bf4
            public NoopGpgsGameStatsClient()
            {
            }
        }

        // PORTED_RVA: 0x5868b4c
        public static global::Assets.Core.Manager.GpgsGameStats.IGpgsGameStatsClient Create(global::Assets.Core.Manager.GameManager manager)
        {
            if (manager == null)
            {
                return new global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatsClientFactory.NoopGpgsGameStatsClient();
            }

            return new global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatsClientFactory.PlayGamesGpgsGameStatsClient();
        }
    }
}
