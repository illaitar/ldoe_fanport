// PORTED_CLASS: Client.Auth.Analytics.AuthAnalyticsConsts
using System;
using Client.Auth.KefirId;

namespace Client.Auth.Analytics
{
    public static class AuthAnalyticsConsts
    {
        public static class Action
        {
            public const string Auto = "auto";
            public const string Settings = "settings";
            public const string Kefir = "kefir";
            public const string ButtonClick = "button_click";
        }

        public static class Label
        {
            public const string Login = "login";
            public const string LoginGuest = "login_guest";
            public const string LoginLegacy = "login_legacy";
            public const string Logout = "logout";
            public const string Connect = "connect";
        }

        public static class Button
        {
            public const string SignInGuest = "sign_in_guest";
            public const string SignInKefirId = "sign_in_kefir_id";
            public const string ProviderGoogle = "provider_google";
            public const string ProviderApple = "provider_apple";
            public const string ProviderGpgs = "provider_gpgs";
            public const string ProviderHuawei = "provider_huawei";
            public const string ProviderGameCenter = "provider_game_center";
            public const string ProviderAppleSdk = "provider_apple_sdk";
            public const string SettingsLink = "settings_link";
            public const string SettingsGoToAccount = "settings_go_to_account";
            public const string SettingsLogout = "settings_logout";
            public const string SwitchConfirm = "switch_confirm";
            public const string SwitchCancel = "switch_cancel";

            // PORTED_RVA: 0x53c465c
            public static string ForProvider(KefirIdProviderType type)
            {
                switch (type)
                {
                    case KefirIdProviderType.GoogleSignInBrowser:
                        return ProviderGoogle;
                    case KefirIdProviderType.GooglePlayGames:
                        return ProviderGpgs;
                    case KefirIdProviderType.AppleSignIn:
                        return ProviderAppleSdk;
                    case KefirIdProviderType.AppleGameCenter:
                        return ProviderGameCenter;
                    case KefirIdProviderType.HuaweiMobileServices:
                        return ProviderHuawei;
                    case KefirIdProviderType.AppleSignInBrowser:
                        return ProviderApple;
                    default:
                        throw new ArgumentOutOfRangeException("type", type, null);
                }
            }
        }

        public const string Category = "link_account";
    }
}
