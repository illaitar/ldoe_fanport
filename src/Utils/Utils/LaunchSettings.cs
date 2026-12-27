// PORTED_CLASS: Utils.LaunchSettings
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Utils
{
    [global::System.Serializable]
    public class LaunchSettings
    {
        [global::UnityEngine.TooltipAttribute("Сбросить сингловые данные до состояния в player.json и синхронные данные до состояния в printed_hybrid_storage.json")]
        public bool _saveReset;
        [global::UnityEngine.TooltipAttribute("Использовать оффлайн режим - не подключаться к серверу и играть локально в редакторе")]
        public bool _isOfflineServer;
        [global::UnityEngine.TooltipAttribute("Internal - сервер этой рабочей копии внутри редактора. External - отдельный процесс с сервером из ветки ниже, только в редакторе; база общая с Internal")]
        public global::Utils.OfflineServerMode _offlineServerMode;
        [global::UnityEngine.TooltipAttribute("Ветка origin, из которой собирается внешний оффлайн-сервер; перед сборкой делается git fetch")]
        public string _offlineServerBranch;
        [global::UnityEngine.TooltipAttribute("Отправлять сейв на сервер при изменении сингловых данных (CryptoManager.cs)")]
        public bool _sendSaveToServer;
        [global::UnityEngine.TooltipAttribute("Выбрать, откуда брать ldoez_config.json")]
        public global::Kefir.AppConfig _config;
        [global::UnityEngine.TooltipAttribute("Ссылка для Remote-опции, откуда брать ldoez_config.json")]
        public string _remoteConfigUrl;
        [global::UnityEngine.TooltipAttribute("Гонять авторизацию через внешний AuthMockServer (GHK-мок) вместо клиентского мока. В редакторе мок поднимается сам на адресе auth_service.url из конфига. Несовместимо с оффлайн-режимом")]
        public bool _useExternalAuthMock;
        [global::UnityEngine.TooltipAttribute("Подменить браузер входа Kefir ID фейком (jwt возвращается сам). Для ручной проверки входа в редакторе: настоящий deeplink в редактор не приходит")]
        public bool _useFakeSignInBrowser;
        [global::UnityEngine.TooltipAttribute("Войти под игроком по его ghk-token. Токен используется вместо сохранённого и в хранилище редактора не записывается. Работает только в редакторе. Config должен указывать на окружение, которое выдало токен")]
        public string _ghkToken;
        [global::UnityEngine.TooltipAttribute("Использовать настройки для SupportBuild")]
        public bool _isSupportBuild;
        [global::UnityEngine.TooltipAttribute("Загружать справочники по ссылке из конфига")]
        public global::Kefir.ReferencesLocation _references;
        [global::UnityEngine.TooltipAttribute("Возможность совершать фейковые платежи без сервера")]
        public bool _testPayments;
        [global::UnityEngine.TooltipAttribute("Возможность совершать тестовые платежи сервером")]
        public bool _useTestPaymentsProvider;
        [global::UnityEngine.TooltipAttribute("Возможность подменять DevToDev hash ID на тестовый")]
        public bool _useTestDTDHashId;
        [global::UnityEngine.TooltipAttribute("Тип тестового DevToDev hash ID")]
        public global::Utils.TestDevToDevIdProvider _DTDHashIdProvider;
        [global::UnityEngine.TooltipAttribute("Тестовое значение DevToDev hash ID")]
        public int _customDTDHashId;
        [global::UnityEngine.TooltipAttribute("Возможность активации ру-региона для тестирования транзакций")]
        public bool _useTestISOCurrencyCode;
        [global::UnityEngine.TooltipAttribute("Используемый ISO currency code для транзакций")]
        public string _testISOCurrencyCode;
        [global::UnityEngine.TooltipAttribute("Показывать на старте диалог с выбором серверов")]
        public bool _showServerSelectionDialog;
        [global::UnityEngine.TooltipAttribute("Использовать MockNotificationsManager")]
        public bool _mockNotification;
        [global::UnityEngine.TooltipAttribute("Разрешить загрузку локальных референсов на устройстве")]
        public bool _isMobileLocalReference;
        [global::UnityEngine.TooltipAttribute("Включить вывод fps на экране")]
        public bool _hudFps;
        [global::UnityEngine.TooltipAttribute("Включить вывод ping на экране")]
        public bool _hudPing;
        [global::UnityEngine.TooltipAttribute("Включить вывод сетевой статистики для батла на экране")]
        public bool _networkStatistic;
        [global::UnityEngine.TooltipAttribute("Сыпать в логи межкластерые сообщения и обращения к БД на сервере")]
        public bool _debugClusterMessages;
        [global::UnityEngine.TooltipAttribute("Разрешить отрисовку линий и лучей")]
        public bool _isDebugDraw;
        [global::UnityEngine.TooltipAttribute("Скрыть кнопку открытия панели читов на экране. Сама панель и её консоль на эту сессию недоступны, читы остаются в редакторе: LDoE/Cheats/Cheats Window")]
        public bool _hideCheatTrigger;
        [global::UnityEngine.TooltipAttribute("Оптимизации памяти для устройств с малым количеством памяти")]
        public bool _isLowMemory;
        [global::UnityEngine.TooltipAttribute("Производительность устройства")]
        public global::Kefir.DevicePerformanceType _devicePerformanceType;
        [global::UnityEngine.TooltipAttribute("Включить 60 fps")]
        public bool _fps60;
        [global::UnityEngine.TooltipAttribute("Прерывать загрузку конфига")]
        public bool _failConfigLoad;
        [global::UnityEngine.TooltipAttribute("Загрузить Sync references из Common/References вместо sync reference url")]
        public bool _isLocalSyncReferences;
        [global::UnityEngine.TooltipAttribute("Приводить Binary Stream в данных баттла в читаемый формат")]
        public bool _isServerDataBinaryRepresentation;

        // PORTED_RVA: 0x9e6e4b0
        public LaunchSettings()
        {
            _saveReset = true;
            _config = global::Kefir.AppConfig.Local;
            _remoteConfigUrl = "http://stage.ldoe.kefirgames.ru/static/develop/ldoez_config.json.gz";
            _useTestPaymentsProvider = true;
            _customDTDHashId = -1;
            _testISOCurrencyCode = "RUB";
            _devicePerformanceType = global::Kefir.DevicePerformanceType.Middle;
            _fps60 = true;
        }
    }
}
