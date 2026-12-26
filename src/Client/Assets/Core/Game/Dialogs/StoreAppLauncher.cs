// PORTED_CLASS: Assets.Core.Game.Dialogs.StoreAppLauncher
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Manager.ConnectionInitializers;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Game.Dialogs
{
    public static class StoreAppLauncher
    {
        public enum UrlType
        {
            Regular = 0,
            Instant = 1,
        }

        private static IStoreAppLaunchStrategy _storeAppLaunchStrategy;
        private static Dictionary<UrlType, string> _cachedUrls;

        // PORTED_RVA: 0x4d37f5c
        private static IStoreAppLaunchStrategy StoreAppLaunchStrategy => _storeAppLaunchStrategy ??= GetStoreAppLaunchStrategy();

        // PORTED_RVA: 0x4d37fd0
        private static IStoreAppLaunchStrategy GetStoreAppLaunchStrategy()
        {
            return new DefaultStoreAppLaunchStrategy();
        }

        // PORTED_RVA: 0x4d3802c
        public static string GetAppUrl(UrlType type, ConnectionInfo connectionInfo)
        {
            if (_cachedUrls == null)
            {
                switch (Platform.CurrentLdoePlatform)
                {
                    case LdoePlatform.Mobile:
                        if (Platform.CurrentDevice != Platform.Device.Mobile)
                        {
                            _cachedUrls = GetDefaultAppUrls();
                            break;
                        }
                        switch (Platform.CurrentMobile)
                        {
                            case Platform.Mobile.Android:
                                switch (Platform.CurrentAndroid)
                                {
                                    case Platform.Android.Google:
                                        _cachedUrls = GetGoogleAppUrls();
                                        break;
                                    case Platform.Android.Samsung:
                                        _cachedUrls = GetSamsungAppUrls();
                                        break;
                                    case Platform.Android.Amazon:
                                        _cachedUrls = GetAmazonAppUrls();
                                        break;
                                    case Platform.Android.Huawei:
                                        _cachedUrls = GetHuaweiAppUrls();
                                        break;
                                    case Platform.Android.RuStore:
                                        _cachedUrls = GetRuStoreAppUrls();
                                        break;
                                    case Platform.Android.AppBazar:
                                        _cachedUrls = GetAppBazarAppUrls();
                                        break;
                                    case Platform.Android.Catappult:
                                        _cachedUrls = GetCatappultAppUrls();
                                        break;
                                    case Platform.Android.Xiaomi:
                                        _cachedUrls = GetXiaomiAppUrls(connectionInfo);
                                        break;
                                    case Platform.Android.Kefir:
                                        _cachedUrls = GetKefirAndroidAppUrls();
                                        break;
                                    default:
                                        throw new ArgumentOutOfRangeException("CurrentAndroid", Platform.CurrentAndroid, null);
                                }
                                break;
                            case Platform.Mobile.Ios:
                                _cachedUrls = GetIosAppUrls();
                                break;
                            default:
                                throw new ArgumentOutOfRangeException("CurrentMobile", Platform.CurrentMobile, null);
                        }
                        break;
                    case LdoePlatform.Pc:
                    case LdoePlatform.Support:
                    case LdoePlatform.UITest:
                        _cachedUrls = GetDefaultAppUrls();
                        break;
                    default:
                        throw new ArgumentOutOfRangeException("CurrentLdoePlatform", Platform.CurrentLdoePlatform, null);
                }
            }
            return _cachedUrls[type];
        }

        // PORTED_RVA: 0x4d391c4
        public static IAwaiter<Unit> LaunchAppUpdateAsync(string appUrl)
        {
            return StoreAppLaunchStrategy.LaunchAppUpdateAsync(appUrl);
        }

        // PORTED_RVA: 0x4d3926c
        public static IAwaiter<Unit> OpenAppInStoreAsync(string appUrl)
        {
            return StoreAppLaunchStrategy.OpenAppInStoreAsync(appUrl);
        }

        // PORTED_RVA: 0x4d38384
        private static Dictionary<UrlType, string> GetDefaultAppUrls()
        {
            return new Dictionary<UrlType, string>
            {
                { UrlType.Regular, "https://play.google.com/store/apps/details?id=zombie.survival.craft.z" },
                { UrlType.Instant, "market://details?id=zombie.survival.craft.z" },
            };
        }

        // PORTED_RVA: 0x4d38458
        private static Dictionary<UrlType, string> GetIosAppUrls()
        {
            return new Dictionary<UrlType, string>
            {
                { UrlType.Regular, "https://itunes.apple.com/app/id1241932094" },
                { UrlType.Instant, "itms-apps://itunes.apple.com/app/id1241932094" },
            };
        }

        // PORTED_RVA: 0x4d3852c
        private static Dictionary<UrlType, string> GetGoogleAppUrls()
        {
            return new Dictionary<UrlType, string>
            {
                { UrlType.Regular, "https://play.google.com/store/apps/details?id=zombie.survival.craft.z" },
                { UrlType.Instant, "market://details?id=zombie.survival.craft.z" },
            };
        }

        // PORTED_RVA: 0x4d38600
        private static Dictionary<UrlType, string> GetSamsungAppUrls()
        {
            return new Dictionary<UrlType, string>
            {
                { UrlType.Regular, "https://galaxystore.samsung.com/detail/zombie.survival.craft.z" },
                { UrlType.Instant, "samsungapps://AppRating/zombie.survival.craft.z" },
            };
        }

        // PORTED_RVA: 0x4d386d4
        private static Dictionary<UrlType, string> GetAmazonAppUrls()
        {
            return new Dictionary<UrlType, string>
            {
                { UrlType.Regular, "http://www.amazon.com/gp/mas/dl/android?p=zombie.survival.craft.z.am" },
                { UrlType.Instant, "amzn://apps/android?p=zombie.survival.craft.z.am" },
            };
        }

        // PORTED_RVA: 0x4d387a8
        private static Dictionary<UrlType, string> GetHuaweiAppUrls()
        {
            return new Dictionary<UrlType, string>
            {
                { UrlType.Regular, "https://appgallery.huawei.com/app/C102082909" },
                { UrlType.Instant, "appmarket://details?id=zombie.survival.craft.z" },
            };
        }

        // PORTED_RVA: 0x4d3887c
        private static Dictionary<UrlType, string> GetRuStoreAppUrls()
        {
            return new Dictionary<UrlType, string>
            {
                { UrlType.Regular, "https://www.rustore.ru/catalog/app/zombie.survival.craft.z" },
                { UrlType.Instant, "https://www.rustore.ru/catalog/app/zombie.survival.craft.z" },
            };
        }

        // PORTED_RVA: 0x4d3893c
        private static Dictionary<UrlType, string> GetAppBazarAppUrls()
        {
            return new Dictionary<UrlType, string>
            {
                { UrlType.Regular, "https://links.appbazar.am/4BWXdYeMJGx66QfA8" },
                { UrlType.Instant, "https://links.appbazar.am/4BWXdYeMJGx66QfA8" },
            };
        }

        // PORTED_RVA: 0x4d389fc
        private static Dictionary<UrlType, string> GetCatappultAppUrls()
        {
            return new Dictionary<UrlType, string>
            {
                { UrlType.Regular, "https://last-day-on-earth.en.aptoide.com/app" },
                { UrlType.Instant, "https://last-day-on-earth.en.aptoide.com/app" },
            };
        }

        // PORTED_RVA: 0x4d38abc
        private static Dictionary<UrlType, string> GetXiaomiAppUrls(ConnectionInfo connectionInfo)
        {
            string text = connectionInfo?.PackageId;
            if (string.IsNullOrEmpty(text))
            {
                text = Application.identifier;
            }
            string text2;
            using (AndroidJavaObject androidJavaObject = new AndroidJavaObject("kefir.games.xiaomi.deeplinksselector.XiaomiDeeplinkSelector", Array.Empty<object>()))
            {
                text2 = androidJavaObject.Call<string>("GetBuildBrand", Array.Empty<object>());
            }
            string text3;
            string text4;
            if (text2.Contains("oppo") || text2.Contains("oneplus") || text2.Contains("realme"))
            {
                text3 = "oaps://mk/dt?pkg=" + text;
                text4 = text3;
            }
            else if (text2.Contains("tecno") || text2.Contains("infinix") || text2.Contains("itel"))
            {
                text3 = "palmplay://thirdlauncher.com/?entryType=AppDetail&_source=push_null_null&packageName=" + text;
                text4 = text3;
            }
            else
            {
                text3 = "https://global.app.mi.com/details?id=" + text;
                text4 = "mimarket://details?id=" + text;
            }
            return new Dictionary<UrlType, string>
            {
                { UrlType.Regular, text3 },
                { UrlType.Instant, text4 },
            };
        }

        // PORTED_RVA: 0x4d39318
        private static void Log(string text)
        {
        }

        // PORTED_RVA: 0x4d39104
        private static Dictionary<UrlType, string> GetKefirAndroidAppUrls()
        {
            return new Dictionary<UrlType, string>
            {
                { UrlType.Regular, "https://ldoe.onelink.me/yNEY/new_version" },
                { UrlType.Instant, "https://ldoe.onelink.me/yNEY/new_version" },
            };
        }

        // PORTED_RVA: 0x4d3931c
        private static void ResetStatics()
        {
            _storeAppLaunchStrategy = null;
            _cachedUrls = null;
        }
    }
}
