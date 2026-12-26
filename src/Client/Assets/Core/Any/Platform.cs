// PORTED_CLASS: Assets.Core.Any.Platform
using System;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Any
{
    public static class Platform
    {
        public enum Environment
        {
            Editor = 0,
            Runtime = 1,
        }

        public enum Build
        {
            Develop = 0,
            Release = 1,
        }

        public enum Device
        {
            Standalone = 0,
            Mobile = 1,
        }

        public enum Mobile
        {
            None = 0,
            Android = 1,
            Ios = 2,
        }

        public enum Android
        {
            None = 0,
            Google = 1,
            Samsung = 2,
            Amazon = 3,
            Huawei = 4,
            RuStore = 5,
            AppBazar = 6,
            Catappult = 7,
            Xiaomi = 8,
            Kefir = 9,
        }

        public enum Store
        {
            None = 0,
            RuStore = 1,
            Yandex = 2,
            Yookassa = 3,
        }

        public static readonly Environment CurrentEnvironment;
        public static readonly Build CurrentBuild;
        public static readonly LdoePlatform CurrentLdoePlatform;
        public static readonly Device CurrentDevice;
        public static readonly Mobile CurrentMobile;
        public static readonly Android CurrentAndroid;
        public static readonly string CurrentName;

        // PORTED_RVA: 0x532363c
        public static bool CurrentPlaying => Application.isPlaying;

        // PORTED_RVA: 0x532368c
        static Platform()
        {
            CurrentEnvironment = GetEnvironment();
            CurrentBuild = GetBuild();
            CurrentLdoePlatform = GetLdoePlatform();
            CurrentDevice = GetDevice();
            CurrentMobile = GetMobile();
            CurrentAndroid = GetAndroid();
            CurrentName = GetPlatformName(CurrentLdoePlatform, CurrentDevice, CurrentMobile, CurrentAndroid);
        }

        // PORTED_RVA: 0x5323964
        public static string GetLogSetup()
        {
            return string.Concat(new string[]
            {
                "[Platform Setup]: ",
                string.Format("env=<color=yellow>{0}</color>", CurrentEnvironment),
                " ",
                string.Format("build=<color=yellow>{0}</color>", CurrentBuild),
                " ",
                string.Format("ldoe=<color=yellow>{0}</color>", CurrentLdoePlatform),
                " ",
                string.Format("device=<color=yellow>{0}</color>", CurrentDevice),
                " ",
                string.Format("mobile=<color=yellow>{0}</color>", CurrentMobile),
                " ",
                string.Format("android=<color=yellow>{0}</color>", CurrentAndroid),
                " ",
                "name=<color=yellow>" + CurrentName + "</color>"
            });
        }

        // PORTED_RVA: 0x5323708
        private static Environment GetEnvironment()
        {
            return Environment.Runtime;
        }

        // PORTED_RVA: 0x5323710
        private static Build GetBuild()
        {
            return Build.Release;
        }

        // PORTED_RVA: 0x5323718
        private static LdoePlatform GetLdoePlatform()
        {
            return LdoePlatform.Mobile;
        }

        // PORTED_RVA: 0x5323720
        private static Device GetDevice()
        {
            return Device.Mobile;
        }

        // PORTED_RVA: 0x5323728
        private static Mobile GetMobile()
        {
            return Mobile.Android;
        }

        // PORTED_RVA: 0x5323730
        private static Android GetAndroid()
        {
            return Android.Google;
        }

        // PORTED_RVA: 0x5323738
        private static string GetPlatformName(LdoePlatform ldoePlatform, Device currentDevice, Mobile currentMobile, Android currentAndroid)
        {
            switch (ldoePlatform)
            {
                case LdoePlatform.Mobile:
                    if (currentDevice == Device.Standalone)
                    {
                        return "android";
                    }

                    switch (currentMobile)
                    {
                        case Mobile.Ios:
                            return "ios";
                        case Mobile.Android:
                            switch (currentAndroid)
                            {
                                case Android.Google:
                                    return "android";
                                case Android.Samsung:
                                    return "samsung";
                                case Android.Amazon:
                                    return "amazon";
                                case Android.Huawei:
                                    return "huawei";
                                case Android.RuStore:
                                    return "rustore";
                                case Android.AppBazar:
                                    return "appbazar";
                                case Android.Catappult:
                                    return "catappult";
                                case Android.Xiaomi:
                                    return "xiaomi";
                                case Android.Kefir:
                                    return "kefir_android";
                                default:
                                    throw new ArgumentOutOfRangeException("currentAndroid", currentAndroid, null);
                            }
                        default:
                            throw new ArgumentOutOfRangeException("currentMobile", currentMobile, null);
                    }
                case LdoePlatform.Pc:
                    return "pc";
                case LdoePlatform.Support:
                case LdoePlatform.UITest:
                    return "android";
                default:
                    throw new ArgumentOutOfRangeException("ldoePlatform", ldoePlatform, null);
            }
        }
    }
}
