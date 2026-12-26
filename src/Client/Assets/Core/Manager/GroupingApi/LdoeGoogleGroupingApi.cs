// PORTED_CLASS: Assets.Core.Manager.GroupingApi.LdoeGoogleGroupingApi
namespace Assets.Core.Manager.GroupingApi
{
    public class LdoeGoogleGroupingApi
    {
        private readonly global::Assets.Core.Manager.GameManager _manager;
        private global::Unity.GoogleGroupingApi.IGoogleGroupingApi _googleGroupingApi;
        private global::UnityEngine.Coroutine _updateCoroutineInstance;
        private global::Assets.Core.Models.Resources.IExperienceResource _experienceResource;
        private bool _platformWithGoogle;
        private const string RecentOpenTagKey = "recent_open";
        private const string LevelTagKey = "level";
        private const string PayerTagKey = "payer";
        private const string PaymentsTagKey = "payments";
        private const string RevenueTagKey = "revenue";
        private const string RecentPurchaseTagKey = "recent_purchase";

        // PORTED_RVA: 0x586596c
        public LdoeGoogleGroupingApi(global::Assets.Core.Manager.GameManager manager)
        {
            _manager = manager;
            _platformWithGoogle = CalculateIfPlatformWithGoogle();
            _googleGroupingApi = new global::Unity.GoogleGroupingApi.FakeGoogleGroupingApi();
        }

        // PORTED_RVA: 0x5865a08
        private bool CalculateIfPlatformWithGoogle()
        {
            return global::Assets.ThirdParty.NativeUtils.AndroidNativeUtils.IsGooglePlayServicesAvailable;
        }

        // PORTED_RVA: 0x5865a10
        private global::Unity.GoogleGroupingApi.IGoogleGroupingApi CreateGoogleGroupingApi(bool enabled, global::Assets.Core.Manager.GameManager manager)
        {
            Log(string.Format("CreateGoogleGroupingApi Start, enabled: {0}, _platformWithGoogle: {1}", enabled, _platformWithGoogle));
            if (!enabled || !_platformWithGoogle)
            {
                Log("CreateGoogleGroupingApi FakeGoogleGroupingApi");
                return new global::Unity.GoogleGroupingApi.FakeGoogleGroupingApi();
            }

            Log("CreateGoogleGroupingApi GoogleGroupingApi");
            global::Assets.Core.Manager.GroupingApi.JsonSerializer serializer = new global::Assets.Core.Manager.GroupingApi.JsonSerializer();
            global::Assets.Core.Manager.GroupingApi.GoogleGroupingApiContext context = new global::Assets.Core.Manager.GroupingApi.GoogleGroupingApiContext(manager, serializer);
            return new global::Unity.GoogleGroupingApi.GoogleGroupingApi(context);
        }

        // PORTED_RVA: 0x5865b94
        public void Start(bool clearCache)
        {
            Stop();
            bool enabled = CheckIfEnabled();
            _googleGroupingApi = CreateGoogleGroupingApi(enabled, _manager);
            if (!enabled || !_platformWithGoogle)
            {
                return;
            }

            if (clearCache)
            {
                _googleGroupingApi.Clear();
            }

            _googleGroupingApi.Start();
            _updateCoroutineInstance = _manager.StartCoroutine(UpdateCoroutine());
            RegisterRecentOpen(GetTsNow());
            ReRegisterExperienceResource(_manager.Player.Resources.Get<global::Assets.Core.Models.Resources.IExperienceResource>("experience"));
            RegisterLevel(_experienceResource);
            RegisterTransactionsCount();
            long revenue = RegisterRevenue();
            RegisterPayer(revenue);
            RegisterRecentPurchase();
        }

        // PORTED_RVA: 0x5865f1c
        private bool CheckIfEnabled()
        {
            bool enabled = _manager.ConnectionInfo.GoogleGroupingAPI.Item2;
            Log(string.Format("GoogleGroupingApiContext CheckIfEnabled enabled: {0}", enabled));
            return enabled;
        }

        // PORTED_RVA: 0x5866018
        private long GetTsNow()
        {
            return (long)_manager.TsNow.Now;
        }

        // PORTED_RVA: 0x58660e4
        private void RegisterRecentOpen(long ts)
        {
            SendTag(global::Unity.GoogleGroupingApi.DataConverter.GenerateTimeTag(RecentOpenTagKey, ts));
        }

        // PORTED_RVA: 0x5866318
        private void RegisterLevel(global::Assets.Core.Models.Resources.IExperienceResource experienceResource)
        {
            SendTag(global::Unity.GoogleGroupingApi.DataConverter.GenerateIntTag(LevelTagKey, experienceResource.CurrentLevelIndex));
        }

        // PORTED_RVA: 0x58664c8
        private long RegisterRevenue()
        {
            long revenue = (long)_manager.TransactionManager.SummaryTransactionsCost();
            SendTag(global::Unity.GoogleGroupingApi.DataConverter.GenerateIntTag(RevenueTagKey, revenue));
            return revenue;
        }

        // PORTED_RVA: 0x5866420
        private void RegisterTransactionsCount()
        {
            int count = _manager.TransactionManager.Transactions.GetCount();
            SendTag(global::Unity.GoogleGroupingApi.DataConverter.GenerateIntTag(PaymentsTagKey, count));
        }

        // PORTED_RVA: 0x586658c
        private void RegisterPayer(long revenue)
        {
            SendTag(global::Unity.GoogleGroupingApi.DataConverter.GenerateBoolTag(PayerTagKey, revenue > 0L));
        }

        // PORTED_RVA: 0x5866618
        private void RegisterRecentPurchase()
        {
            long ts = (long)_manager.TransactionManager.Transactions.LastTransactionTs;
            SendTag(global::Unity.GoogleGroupingApi.DataConverter.GenerateTimeTag(RecentPurchaseTagKey, ts));
        }

        // PORTED_RVA: 0x586616c
        private void ReRegisterExperienceResource(global::Assets.Core.Models.Resources.IExperienceResource experienceResource)
        {
            if (_experienceResource != null)
            {
                _experienceResource.LevelChanged -= OnLevelChanged;
                _experienceResource = null;
            }

            _experienceResource = experienceResource;
            _experienceResource.LevelChanged += OnLevelChanged;
        }

        // PORTED_RVA: 0x586677c
        private void OnLevelChanged(global::Assets.Core.Models.Resources.IResource resource, int oldvalue, int newvalue)
        {
            SendTag(global::Unity.GoogleGroupingApi.DataConverter.GenerateIntTag(LevelTagKey, newvalue));
        }

        // PORTED_RVA: 0x5866804
        public void RegisterPurchase()
        {
            if (_googleGroupingApi == null)
            {
                return;
            }

            long revenue = RegisterRevenue();
            RegisterPayer(revenue);
            RegisterRecentPurchase();
            RegisterTransactionsCount();
        }

        // PORTED_RVA: 0x5865e40
        public void Stop()
        {
            if (_updateCoroutineInstance != null)
            {
                _manager.StopCoroutine(_updateCoroutineInstance);
                _updateCoroutineInstance = null;
            }

            _googleGroupingApi?.Stop();
        }

        // PORTED_RVA: 0x58666d0
        private void SendTag(string data)
        {
            _googleGroupingApi.SendTag(data);
        }

        // PORTED_RVA: 0x5865fac
        private global::System.Collections.IEnumerator UpdateCoroutine()
        {
            while (true)
            {
                _googleGroupingApi.Update();
                yield return null;
            }
        }

        // PORTED_RVA: 0x5866864
        public void Clear()
        {
            _googleGroupingApi?.Clear();
        }

        // PORTED_RVA: 0x5865b90
        public void Log(string text)
        {
        }
    }
}
