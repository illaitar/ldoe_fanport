// PORTED_CLASS: Assets.Core.Manager.GpgsAchievements.GpgsAchievementsClientFactory
using System;
using Assets.Core.Manager.Gpgs;
using GooglePlayGames;
using GooglePlayGames.BasicApi;

namespace Assets.Core.Manager.GpgsAchievements
{
    public static class GpgsAchievementsClientFactory
    {
        private sealed class PlayGamesGpgsAchievementsClient : IGpgsAchievementsClient, IGpgsClient
        {
            // PORTED_RVA: 0x588ecac
            public string Name => "Google Play Games";

            // PORTED_RVA: 0x588ecec
            public bool IsAvailable => UnityEngine.Application.platform == UnityEngine.RuntimePlatform.Android && PlayGamesPlatform.Instance != null;

            // PORTED_RVA: 0x588ecf4
            public bool IsAuthenticated => PlayGamesPlatform.Instance != null && PlayGamesPlatform.Instance.IsAuthenticated();

            // PORTED_RVA: 0x588eca4
            public PlayGamesGpgsAchievementsClient()
            {
            }

            // PORTED_RVA: 0x588ed14
            // PORTED_RVA: 0x588edd0
            // PORTED_RVA: 0x588ef28
            public void Authenticate(Action<bool> callback)
            {
                PlayGamesSignIn.Authenticate(status => callback?.Invoke(status == SignInStatus.Success));
            }

            // PORTED_RVA: 0x588ee18
            public void Unlock(string achievementId, Action<bool> callback)
            {
                if (!IsAuthenticated)
                {
                    callback?.Invoke(false);
                    return;
                }
                PlayGamesPlatform.Instance.UnlockAchievement(achievementId, callback);
            }

            // PORTED_RVA: 0x588ee84
            public void SetStepsAtLeast(string achievementId, int steps, Action<bool> callback)
            {
                if (!IsAuthenticated)
                {
                    callback?.Invoke(false);
                    return;
                }
                PlayGamesPlatform.Instance.SetStepsAtLeast(achievementId, steps, callback);
            }

            // PORTED_RVA: 0x588eef8
            public void ShowAchievementsUI()
            {
                if (!IsAuthenticated)
                {
                    return;
                }
                PlayGamesPlatform.Instance.ShowAchievementsUI();
            }
        }

        private sealed class NoopGpgsAchievementsClient : IGpgsAchievementsClient, IGpgsClient
        {
            // PORTED_RVA: 0x588ef4c
            public string Name => "Noop";

            // PORTED_RVA: 0x588ef8c
            public bool IsAvailable => false;

            // PORTED_RVA: 0x588ef94
            public bool IsAuthenticated => false;

            // PORTED_RVA: 0x588ec9c
            public NoopGpgsAchievementsClient()
            {
            }

            // PORTED_RVA: 0x588ef9c
            public void Authenticate(Action<bool> callback)
            {
                callback?.Invoke(false);
            }

            // PORTED_RVA: 0x588efb8
            public void Unlock(string achievementId, Action<bool> callback)
            {
                callback?.Invoke(false);
            }

            // PORTED_RVA: 0x588efd8
            public void SetStepsAtLeast(string achievementId, int steps, Action<bool> callback)
            {
                callback?.Invoke(false);
            }

            // PORTED_RVA: 0x588eff4
            public void ShowAchievementsUI()
            {
            }
        }

        // PORTED_RVA: 0x588ebf4
        public static IGpgsAchievementsClient Create(GameManager manager)
        {
            if (manager == null)
            {
                return new NoopGpgsAchievementsClient();
            }
            return new PlayGamesGpgsAchievementsClient();
        }
    }
}
